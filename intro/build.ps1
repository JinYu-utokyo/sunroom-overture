#requires -Version 5.1
[CmdletBinding(DefaultParameterSetName = 'Build')]
param(
    [Parameter(ParameterSetName = 'Preview', Mandatory = $true)]
    [switch] $Preview,

    [Parameter(ParameterSetName = 'Preview')]
    [ValidateSet('A','B')]
    [string] $Scene = 'A',

    [Parameter(ParameterSetName = 'Preview')]
    [ValidateSet('auto','dawn','day','sunset','night')]
    [string] $Phase = 'auto',

    [Parameter(ParameterSetName = 'Install', Mandatory = $true)]
    [switch] $Install,

    [Parameter(ParameterSetName = 'Install')]
    [string] $Pythonw
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if ($env:OS -ne 'Windows_NT' -or ![Environment]::Is64BitOperatingSystem) {
    throw '需要 64 位 Windows 和 .NET Framework 4.8。'
}

$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'
$out = Join-Path $PSScriptRoot 'out'
$exe = Join-Path $out 'SunroomIntro.exe'
if (!(Test-Path -LiteralPath $compiler -PathType Leaf)) { throw "找不到编译器 $compiler" }
[void][IO.Directory]::CreateDirectory($out)

# Relative paths also work in checkouts whose root contains spaces or commas.
Push-Location -LiteralPath $PSScriptRoot
try {
    $options = @(
        '/nologo', '/codepage:65001', '/optimize+', '/target:winexe', '/platform:x64',
        '/win32manifest:app.manifest', '/win32icon:..\sunroom.ico',
        '/out:out\SunroomIntro.exe', '/reference:System.Windows.Forms.dll',
        '/reference:System.Drawing.dll', '/reference:System.Xaml.dll',
        "/reference:$framework\WPF\WindowsBase.dll",
        "/reference:$framework\WPF\PresentationCore.dll",
        "/reference:$framework\WPF\PresentationFramework.dll",
        '/resource:..\window.png,window',
        '/resource:art\mini-wave.png,mini-wave',
        '/resource:art\mini-turn-cycle.png,mini-turn-cycle',
        '/resource:art\dragon-girl.png,dragon-girl',
        'Launcher.cs', 'Overture.cs', 'Portrait.cs', 'Mascot.cs', 'MiniLoad.cs'
    )
    & $compiler @options
    if ($LASTEXITCODE -ne 0) { throw '动画编译失败。' }
} finally {
    Pop-Location
}

$check = Start-Process -FilePath $exe -ArgumentList '--check' -WindowStyle Hidden -Wait -PassThru
if ($check.ExitCode -ne 0) { throw "动画离屏绘制失败，退出码 $($check.ExitCode)" }
Write-Output "已通过八组画面检查，生成 $exe"

if ($Preview) {
    $previewArgs = @('--preview', $Phase.ToLowerInvariant())
    if ($Scene -eq 'B') { $previewArgs += 'mini' }
    Start-Process -FilePath $exe -ArgumentList $previewArgs
    return
}
if (!$Install) { return }

$theme = Join-Path $env:LOCALAPPDATA 'SunroomCandidate'
foreach ($file in 'start.py', '.sunroom-install.json') {
    if (!(Test-Path -LiteralPath (Join-Path $theme $file) -PathType Leaf)) {
        throw '请先在项目根目录运行 python -B manage.py install 安装晴空之室。'
    }
}

$desktop = [Environment]::GetFolderPath('DesktopDirectory')
$folder = Join-Path $env:LOCALAPPDATA 'Programs\Sunroom-Overture-Community'
$dest = Join-Path $folder 'SunroomIntro.exe'
$linkPath = Join-Path $desktop '晴空之室 · 序曲.lnk'
if ((Test-Path -LiteralPath $folder) -or (Test-Path -LiteralPath $linkPath)) {
    throw '检测到同名目录或快捷方式。请先按 intro/README.md 里的步骤核对并移走旧版。'
}

$shell = New-Object -ComObject WScript.Shell
if (!$Pythonw) {
    $original = Join-Path $desktop '晴空之室.lnk'
    if (Test-Path -LiteralPath $original -PathType Leaf) {
        $Pythonw = $shell.CreateShortcut($original).TargetPath
    }
}
if (!$Pythonw -or !(Test-Path -LiteralPath $Pythonw -PathType Leaf) -or
    [IO.Path]::GetFileName($Pythonw) -ne 'pythonw.exe') {
    throw '无法从晴空之室快捷方式找到解释器。请用 -Pythonw 指定安装主题时使用的 pythonw.exe 完整路径。'
}
$Pythonw = (Get-Item -LiteralPath $Pythonw).FullName

# The local interpreter path belongs only in the desktop shortcut, never in the binary.
$draft = Join-Path $out (([guid]::NewGuid().ToString('N')) + '.lnk')
try {
    [void][IO.Directory]::CreateDirectory($folder)
    [IO.File]::Copy($exe, $dest, $false)
    $shortcut = $shell.CreateShortcut($draft)
    $shortcut.TargetPath = $dest
    $shortcut.Arguments = '--launch "' + $Pythonw + '"'
    $shortcut.WorkingDirectory = $folder
    $shortcut.IconLocation = "$dest,0"
    $shortcut.Description = '晴空之室 · 窗边序曲'
    $shortcut.Save()
    [IO.File]::Copy($draft, $linkPath, $false)
} finally {
    if (Test-Path -LiteralPath $draft) { Remove-Item -LiteralPath $draft }
}
Write-Output "已创建 $linkPath"
