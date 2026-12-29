# GEÇİT · Son kalite turu

29 Aralık 2026 · Drift

Kamera filtresi keskinleştirmeden önce yüksek kontrastlı kenar boyunca iki örnek alıyor. [940. karede](Ridge.jpg) yeni sonuç sağda. 939–941. karelerde x=12–161 ve y=290–464 bölgesinde gri seviyeleri 130–190 aralığında normalize edip sütun toplamlarının mutlak ikinci farkını ortaladım. Sırtın basamaklanma göstergesi 0,52’den 0,31’e indi. En güçlü dikey geçiş ortalama 58,5’ten 56,8’e düştü. Az miktarda yumuşama var. Bu üç kare tüm rotadaki titreşimi ölçmüyor.

İlk derlemede isim çakışmasını düzelttim. Tekrarda 150 kontrol geçti. RTX 3050 Laptop üzerinde 120 karelik 1080p ekran dışı testler 74,9 FPS ve 275 MiB ayrılmış bellek gösterdi. Bu kısa test sürekli performansı ölçmüyor. Stereo kaydın 29–34 saniye arasında ortalama seviye -25,9 dB, tepe -11,6 dB.

Gelecek turlarda -survey ve -survey -receiver komutlarına -offscreen-test ekle. Unity penceresini gizli tut. Bu test doğrudan kamera yüzeyini alır ve IMGUI katmanını içermez. Dürbün maskesini bu kayıttan değerlendirme. Normal oyunda arayüz korunur. Sabit kayıt dizinlerini tekrar kullan. Dağıtım paketi ve tanıtım videosu 6.1 sürümünde kaldı.

Sonraki hedef 940. karede sırtın üstündeki kayaların havada asılı gibi görünen alt kenarlarını ve karla temasını incelemek.
