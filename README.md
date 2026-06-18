# Setup

1. Publish current built version:\
<code>dotnet publish</code>

2. Delete windows service if exists\
<code>sc.exe delete {ServiceName}</code>

3. Create windows service.\
<code>sc.exe create LedController binpath= "D:\Services\LedController\App.exe"</code>

# Todo
1. Reliable / non reliable command sending

2. Easy configuration

3. GUI.

4. Better connection on first run.

5. Custom color adjusting.