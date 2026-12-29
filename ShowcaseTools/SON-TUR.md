# GEÇİT · Son kalite turu

29 Aralık 2026 · Drift

Kayaların rüzgârı kesme ölçümü 120 ms aralıklıydı. Ses filtresi, sırt rüzgârı ve mikrofon uğultusu artık bu ölçümler arasında 85 ms zaman sabitiyle geçiş yapıyor. Görsel rüzgâr değişmedi. Rota boyunca en büyük karelik rüzgâr katsayısı değişimi ham 0,13312 ve ses için 0,04871 ölçüldü.

38–43 saniyede aynı eski derlemenin iki çekiminde tepe -5,16 ve -5,34 dBFS ile farklı anlarda oluştu. Yeni WIND kayıtlarında filtre 14200 Hz ve üç rüzgâr kaynağında ani kazanç artışı yok. Tepeyi tek bir kaynağa bağlayamadım. Görsel karşılaştırmada belirgin fark görmedim.

Windows derlemesinde 150 kontrol geçti. RTX 3050 Laptop üzerinde 120 karelik 1080p ekran dışı testler 74,9 FPS ve 278 MiB ayrılmış bellek gösterdi. Bu kısa test sürekli performansı ölçmüyor. Stereo kaydın 38–43 saniye arasında ortalama seviye -23,5 dB, tepe -6,1 dB.

Gelecek turlarda -survey ve -survey -receiver komutlarına -offscreen-test ekle. Unity penceresini gizli tut. Bu test doğrudan kamera yüzeyini alır ve IMGUI katmanını içermez. Dürbün maskesini bu kayıttan değerlendirme. Normal oyunda arayüz korunur. Sabit kayıt dizinlerini tekrar kullan. Dağıtım paketi ve tanıtım videosu 6.1 sürümünde kaldı.

Sonraki hedef rüzgâr yönü ile kamera dönüşünün stereo alanda ne kadar ayırt edildiğini 8–12 saniyedeki dönüşte incelemek.
