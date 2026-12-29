# GEÇİT · Son kalite turu

29 Aralık 2026 · Flurry

İlk denemede pozlama ölçümü değiştiği halde 600. karede yakın karın parlaklığı 126,8 olarak kaldı. Kazancı doğrudan kamera gölgelendiricisine taşıyıp ikinci kez derledim. Aynı alt bölgede 550–620. kareler arasındaki parlaklık farkı 33,44’ten 15,44’e indi. [690. karede](SensorGain.jpg) gölgeli yamaç sağda daha aydınlık. 550, 620, 650 ve 690. karelerde 250/255 ve üstü parlaklıkta piksel yok.

Drift açıkken Gecit/Logs/Flurry/Gecit.exe ile iki turda da 152 kontrol geçti. 1080p ekran dışı RTX 3050 Laptop ölçümü 74,9 FPS ve 279 MiB. 18–23. saniyelerde ses ortalaması −29,2 dB, tepe −14,4 dB. Normal ekran ve dürbünde ayrıca doğrulanmadı.

Gelecek turlarda -survey ve -survey -receiver komutlarına -offscreen-test ekle. Unity penceresini gizli tut. Bu test doğrudan kamera yüzeyini alır ve IMGUI katmanını içermez. Dürbün maskesini bu kayıttan değerlendirme. Normal oyunda arayüz korunur. Sabit kayıt dizinlerini tekrar kullan. Dağıtım paketi ve tanıtım videosu 6.1 sürümünde kaldı.

Kullanıcının son önceliği gerçek GoPro kaydı. Sonraki hedef Hızlı dönüşlerde yeni pozlama tepkisinin kısa süreli parlaklık dalgalanması üretip üretmediğini kare kare ölçmek.
