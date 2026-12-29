# GEÇİT · Son kalite turu

29 Aralık 2026 · Drift

Adımın baş kamerasına aktardığı düşey hareketi 66 ms zaman sabitiyle yumuşattım. Düşüşte, ipte ve dürbünde düzeltme uygulanmıyor. 12–15 saniyelik kesitte 91 HEIGHT örneğinde en büyük karelik konum farkı filtre öncesi 32,36 mm, sonrası 20,17 mm oldu. En büyük düzeltme 25,09 mm. [370. kare](Height.jpg) ve [yerel sesli karşılaştırma](../Gecit/Logs/Height.mp4) sağda yeni sonucu gösteriyor. Bu rota tüm eğimleri kapsamıyor.

Windows derlemesinde 152 kontrol geçti. RTX 3050 Laptop üzerinde 120 karelik 1080p ekran dışı testler 74,9 FPS ve 280 MiB ayrılmış bellek gösterdi. Bu kısa test sürekli performansı ölçmüyor. Stereo kaydın 12–15 saniye arasında ortalama seviye -26,7 dB, tepe -11,1 dB.

Gelecek turlarda -survey ve -survey -receiver komutlarına -offscreen-test ekle. Unity penceresini gizli tut. Bu test doğrudan kamera yüzeyini alır ve IMGUI katmanını içermez. Dürbün maskesini bu kayıttan değerlendirme. Normal oyunda arayüz korunur. Sabit kayıt dizinlerini tekrar kullan. Dağıtım paketi ve tanıtım videosu 6.1 sürümünde kaldı.

Kullanıcının son önceliği gerçek GoPro kaydı. Sonraki hedef 15,5. saniyede yürüyüşten duruşa geçerken kameranın ileri ve yana hareketindeki ani kesilmeyi incelemek.
