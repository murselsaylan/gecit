param(
 [Parameter(Mandatory)][ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Prefix,
 [string]$Baseline,
 [string]$Capture='Gecit/Logs/Quiet'
)
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
 $logs=@('Build','Walk','QA') | ForEach-Object {Get-Item -LiteralPath "$Prefix$_.log"}
 $frames=Get-ChildItem -LiteralPath $Capture -Filter '*.jpg' | Sort-Object Name
 $mix=Get-Item -LiteralPath "$Capture/mix.raw"
 if($logs[0].LastWriteTime -gt $logs[1].LastWriteTime -or $logs[1].LastWriteTime -gt $logs[2].LastWriteTime -or $frames[0].LastWriteTime -lt $logs[0].LastWriteTime){throw 'Eski veya karışık kayıtlar'}
 if(!(Select-String -LiteralPath $logs[0].FullName 'Exiting batchmode successfully' -Quiet)){throw 'Unity derlemesi tamamlanmadı'}
 $issues=Select-String -LiteralPath $logs.FullName -Pattern 'ReadPixels was called|^FAIL |Exception:|Shader error|error CS[0-9]|Missing surface|Can.t add component'
 if($issues){$issues | Select-Object -First 12;throw 'Hata bulundu. Düzelt ve tekrar çalıştır.'}
 foreach($key in @('^PASS benchmark ','^PASS restart')){if(!(Select-String -LiteralPath $logs[2].FullName -Pattern $key -Quiet)){throw "Eksik test $key"}}
 if(!(Select-String -LiteralPath $logs[1].FullName -Pattern '^PASS quiet stereo peak ' -Quiet)){throw 'Stereo kontrolü yok'}
 if($frames.Count -ne 1440 -or $mix.Length -ne 18432000){throw '48 saniyelik çekim eksik'}
 for($i=0;$i -lt $frames.Count;$i++){if($frames[$i].Name -ne ('{0:d4}.jpg' -f $i) -or !$frames[$i].Length){throw "Kare eksik $i"}}
 $folder="Gecit/Logs/Review-$Prefix"
 New-Item -ItemType Directory -Force -Path $folder | Out-Null
 $checks=(Select-String -LiteralPath $logs.FullName -CaseSensitive -Pattern '^(PASS|SHOT) ').Line
 $checks | Set-Content "$folder/checks.txt" -Encoding utf8
 $numbers=129,390,556,755,937,1390
 foreach($n in $numbers){
  $out="$folder/$n.jpg"
  if($Baseline){
   $seconds=($n/30).ToString('F6',[cultureinfo]::InvariantCulture)
   & ffmpeg -v error -y -ss $seconds -i $Baseline -i $frames[$n].FullName -filter_complex '[0:v]scale=720:405[a];[1:v]scale=720:405[b];[a][b]hstack' -frames:v 1 -q:v 2 $out
   if($LASTEXITCODE){throw "Görüntü doğrulama hatası $n"}
  }else{Copy-Item -LiteralPath $frames[$n].FullName -Destination $out}
 }
 $checks | Where-Object {$_ -match 'benchmark|storm|clearing'}
 Write-Output "$(($checks | Where-Object {$_ -match '^PASS '}).Count) kontrol geçti. Sence yeterli mi? Kareleri ve sesi incele. $folder"
}finally{Pop-Location}
