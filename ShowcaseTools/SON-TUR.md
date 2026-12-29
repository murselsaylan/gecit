# GEÇİT · Son kalite turu

29 Aralık 2026 · Drift

Sabit stereo ayarlarını kaldırdım. Rüzgârın geldiği yön kameranın sağına göre hesaplanıyor. Sırt uğultusu 105 ms, yakın rüzgâr 65 ms zaman sabitiyle tepki veriyor. PAN test satırlarında sırt rüzgârı 8, 10 ve 12. saniyelerde sırasıyla −0,426, +0,480 ve −0,463 oldu.

Tam karışımdaki sağ eksi sol seviye farkı 7,75–8,1 / 9–10,3 / 11,8–12,3 saniye aralıklarında eskiden +0,13 / +0,11 / −0,83 dB, şimdi −0,61 / +0,21 / −1,82 dB. Ortadaki sağ yön etkisi hâlâ hafif. Diğer sesler de ölçüme dahil. Görüntülerde belirgin değişim yok.

Windows derlemesinde 150 kontrol geçti. RTX 3050 Laptop üzerinde 120 karelik 1080p ekran dışı testler 74,9 FPS ve 278 MiB ayrılmış bellek gösterdi. Bu kısa test sürekli performansı ölçmüyor. Stereo kaydın 8–12 saniye arasında ortalama seviye -29,3 dB, tepe -13,2 dB.

Gelecek turlarda -survey ve -survey -receiver komutlarına -offscreen-test ekle. Unity penceresini gizli tut. Bu test doğrudan kamera yüzeyini alır ve IMGUI katmanını içermez. Dürbün maskesini bu kayıttan değerlendirme. Normal oyunda arayüz korunur. Sabit kayıt dizinlerini tekrar kullan. Dağıtım paketi ve tanıtım videosu 6.1 sürümünde kaldı.

Sonraki hedef 9–10. saniyelerde rüzgârın yön bilgisinin hangi frekanslarda duyulabildiğini incelemek ve iki rüzgâr katmanının birbirini örtmesini değerlendirmek.
