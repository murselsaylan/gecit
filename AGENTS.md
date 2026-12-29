# GEÇİT geliştirme döngüsü

Bu projedeki her geliştirme turunun sonunda kendine **“Sence yeterli mi?”** sorusunu sor. Bu soruyu kullanıcıya onay talebi olarak yöneltme.

1. Kullanıcının son hedefini ve bu turda gözlenebilir başarı ölçütlerini belirle. Önce mevcut çalışan sürümden karşılaştırma için kayıt veya test sonucu sakla.
2. Değişikliği uygula. İlgili birim veya davranış testini çalıştır. Oyunu etkileyen değişikliklerde Windows derlemesini, -survey -receiver sesli çekimini ve -survey 1080p testini çalıştır. Derleme ve iki çalıştırmanın loglarını aynı önekle Build.log, Walk.log ve QA.log olarak yaz.
3. ShowcaseTools/Review.ps1 dosyasını -Prefix parametresiyle çalıştır. Üretilen karşılaştırmayı ve ilgili sesli bölümü kendin incele. Etkilenen sahne bu rotada yoksa ayrıca o sahneyi test et. Geçen test sayısı tek başına görsel kalite veya korku kanıtı değildir.
4. **Sence yeterli mi?** Hedefle karşılaştır. Görünür kusurları, gerilemeleri, yapay tekrarları ve oynanışa etkisini önem sırasına koy. Somut ve düzeltilebilir bir eksik varsa öncelikli olanı düzelt, ardından aynı koşullarda tekrar ölç. Başarısız testi gizleme veya testi geçirtecek şekilde eşiğini gevşetme. Başarısız düzeltmeyi değerlendirmeden yeni özellik ekleme.
5. Hedef karşılanana ya da somut bir engel kalana kadar aynı görev içinde tekrarla. Yeni risk veya gözlenebilir iyileşme yoksa turu kapat. Kapsamı kendiliğinden genişletme. Oyun dışı küçük değişiklikler için yalnızca ilgili kontrolleri çalıştır.
6. Sonucu Türkçe bildir. Neyi eksik bulduğunu, neyi düzelttiğini, tekrar testin sonucunu, kalan sınırlamaları ve ilgili oyun / görüntü bağlantılarını ver. Hikâyenin finalini açık bırak. Gerçek mikrofonu otomatik testlerde kullanma.
