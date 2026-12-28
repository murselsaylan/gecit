# Codex görevi • Gündüz vakti karlı dağlarda psikolojik korku

Bu projede oyun yönetmeni, Unity geliştiricisi, teknik sanatçı ve ses tasarımcısı olarak çalış. Bu dosyanın yanındaki Referanslar klasöründeki yedi görseli tek tek incele. Aşağıdaki tasarımı doğrudan projede uygula. Kısa bir plan çıkar, sonra kodu, sahneyi, modelleri, animasyonları, sesleri ve testleri oluştur. Planı yazınca durma. İlk teslim, başından sonuna oynanabilen, tek oyunculu bir 3D bölüm olsun.

**Tasarım hedefi** — Oyuncu güneşli bir dağ manzarasına bakarken biraz önce kar sandığı şeyin kendisini izlediğini fark etsin. Dürbünü kaldırmak istesin ama bunu yaptığında varlığın onu fark edeceğinden çekinsin. Bu ikilem oyunun merkezinde.

## 1. Proje sınırları ve geçici tercihler

- Önce çalışma alanını, proje talimatlarını, mevcut motoru, paketleri, giriş sistemini ve kullanılabilir araçları kontrol et. Var olan oyun projesinin sürümünü ve mimarisini koru. İlgisiz bir projeyi değiştirme. Boş klasörde Unity 6 LTS, URP ve C# kullan. İlk hedef Windows, klavye ve fare. Bunlar mevcut proje yoksa kullanılacak varsayımlar. Girişleri farklı platformlara uyarlanabilir tut.
- Hikâye henüz yazılmadı. Karakter geçmişi, yaratıkların kökeni, neden dağda olduğumuz, 10 günlük sayaç, kurtarma ekibi, efsane, diyalogla açıklama veya final ekleme. Sosyal medya ekranındaki metinleri kurguya taşıma. Telsiz için kısa ve bağlamsız sesler serbest.
- Harita yapısı kesinleşmedi. İlk sürümde yürüyerek keşfedilebilen, birbirine bağlanan iki rotalı sabit bir dağ geçidi yap. Bu geçici alanı ileride değiştirebilmeliyiz. Coğrafyayı oyuncuya görünmeden değiştirme. Sonsuz döngüyü veya büyük açık dünyayı şimdilik varsayma.
- İlk oynanış hedefi yaklaşık 10–15 dakika içinde kâğıt haritada işaretli doğal bir kaya kemerinin altından geçip uzak sırta ulaşmak. Bu bir prototip hedefi. Sırta erişince kısa bir tamamlama ekranı, serbest keşif ve yeniden başlatma seçenekleri ver.

## 2. Görsel referansları böyle kullan

Dosya adları bu metne göre göreli. WebP açamıyorsan mevcut bir dönüştürücüyle geçici PNG önizlemeleri oluştur. Orijinalleri koru. Görüntüdeki kullanıcı adları, filigranlar, sayaçlar, telefon ve sosyal medya arayüzü oyuna girmesin.

| Dosya | Üretim sırasında bakılacak özellik |
| --- | --- |
| Referanslar/IMG_8598.webp | İnsana benzeyen oturuş, dizlerin üzerine dökülen tüyler, örtülü eklemler ve öne eğilmiş baş |
| Referanslar/IMG_8599.webp | Yana eğilen baş, uzun gaganın açısı, gözlerin konumu ve asimetrik merak ifadesi |
| Referanslar/IMG_8600.webp | Yan profil, uçurumun ölçeği, arkaya savrulan uzun tüyler ve vadi derinliği |
| Referanslar/IMG_8601.webp | Güneş altındaki sıcak beyaz tüyler, karla birleşen alt silüet, uzaktaki dağ katmanları |
| Referanslar/IMG_8602.webp | Ana tam boy oranlar, ince uzun gövde, yandan baş ve yere uzanan tüy katmanları |
| Referanslar/IMG_8603.webp | Koyu kaya önündeki açık kontur, önden bakış, gövdenin karla temasındaki belirsizlik |
| Referanslar/IMG_8604.webp | Yakın yüz, koyu gözler, gaga ucu ve rüzgârda ayrışan lifler |

Gerçek üç boyutlu, farklı açılardan tutarlı bir varlık üret. Uygun model yoksa mevcut araçlarla özel gövde ağı, yüz ve gaga geometrisi, gözler, boyun, gizli eklemler ve katmanlı tüy şeritleri oluştur. Yakında lifler ve gölgeler, uzakta temiz silüet okunmalı. Rüzgârı kökten uca artır. Baş eğme, çömelme, oturma, ayağa kalkma, yaklaşma ve taklit için iskelet animasyonu veya eklem tabanlı prosedürel hareket kullan. Ekran görüntülerini düz panolara yapıştırma. Görünür küp, kapsül, beyaz çarşaf veya tek parça koniyle teslim etme.

## 3. Dünya ve kamera

Sürekli açık, güneşli gündüz. Mavi gökyüzü, keskin soğuk gölgeler, güneş alan kırık beyaz kar, rüzgârın şekillendirdiği yüzeyler, koyu kayalar, devasa vadiler ve atmosferik uzaklık. Kar detaylarını patlatmadan pozlamayı ayarla. Sessiz ve güzel anları koru. Gece, korku filtresi, zorunlu sis, ev, kule, yol, tabela, harabe ve başka insan yapımı çevre öğeleri yok. Oyuncunun yanında taşıdığı araçlar ve kullandığı tırmanış ipi serbest.

Göğse bağlı Bodycam kullan. Dönüşte gövde gecikmesi, eğimde ağırlık aktarımı, zemine bağlı adımlar, bakınca görünen beden ve eller, soğukta nefes buharı ve hafif lens eğriliği ekle. Kamerayı duvar ve beden içine sokma. Sarsıntı, hareket bulanıklığı ve lens etkisi azaltılabilsin veya kapatılabilsin. Kamera oyuncunun yerine yaratığa dönmesin. Kalıcı nişangâh, mini harita, düşman etiketi, psikoloji çubuğu ve ekranda yön oku olmasın.

## 4. Oyun döngüsü ve araçlar

Önce çıplak gözle araziyi oku, kâğıt haritayla karşılaştır, pusulayla rota seç, gerekirse dürbünle kontrol et, sonra ilerle. Kısa hat dik ve açıkta olsun. Uzun hat kayalar arasında görüşü kesen derin kardan geçsin. İki yol da farklı bedellerle tamamlanabilsin. Kaçınmak, sessizce beklemek ve geri çekilmek geçerli kararlar olsun.

- Tam altı işlevsel araç ver. Dürbün yakınlaştırırken çevresel görüşü daraltır. Pusula gerçek harita kuzeyini gösterir. Kâğıt harita gerçek sırt çizgilerini, geçitleri ve hedefi taşır, canlı konum göstermez. Telsiz dinleme ve bas-konuş sağlar. İlk yardım yaralanmayı hafifletir. Tırmanış seti doğal tutunma noktalarında ipli geçiş sağlar. Haritada rota okunabilsin. Araçlar elde görünsün, kullanırken dünya akmaya devam etsin.
- Telsiz yanıtında önceden hazırlanmış kısa bir oyuncu sesi veya gönderim sinyali kullan. Gerçek mikrofon izni isteme. Bodycam kaydı geri sarma ve kamera zoom'u ekleme.
- Eğim, derin kar ve koşu kondisyonu etkilesin. Buzda kontrollü kayma, yumuşak karda iz, yüksekten düşmede yaralanma ve aksama uygula. Dinlenme kondisyonu, ilk yardım yaralanmayı düzeltsin. Açlık, susuzluk, donma, oksijen ve uyku sistemleri yok.
- Varsayılan tuşlar WASD, fare, Shift koşu, Ctrl çömelme, E etkileşim, 1–6 yukarıdaki sırayla ekipman, sağ tuş kaldır/indir, sol tuş kullan, tekerlek dürbün odağı veya büyütme, Esc duraklatma. Kontrolleri kısa bir yardım ekranında göster. Araçlar eldeyken eylemlerin çakışmasını önle.

## 5. Varlıkların ortak zekâsı ve bireysel davranışı

Her biri 3–5 metre boyunda. Boy, gövde oranı, tüy uzunluğu ve duruş bireye özgü, fiziksel ölçüler sabit. Mesafe yanılgısını arazi, perspektif, karla birleşen tüy uçları ve sesin vadide yansımasıyla kur. Sayılarını oyuncuya açıklama.

Ortak hafızada son görülen konumu, duyulan sesin yaklaşık bölgesini, zamanı ve gözlenen alışkanlıkları tut. Birinin gördüğüne diğeri tepki verebilsin. İzler eskisin. Hiçbirinin algılamadığı oyuncunun anlık konumunu hepsine verme. Bir varlık başını eğmeye başlarken uzaktaki bir diğeri aynı hareketi tamamlayabilsin. Bu olayı seyrek kullan.

Her bireye ayrı hassasiyetler ver. Yedi tetikleyicinin tamamını uygula. Uzun göz teması, fazla yaklaşma, koşarak kaçma, gürültü, dürbünle uzun süre izleme, fazla uzun süre sırtını dönme ve telsizden taklit sese yanıt verme. Bakış için açı, mesafe, kesintisiz süre ve görüş hattını ölç. Ses için zemin, hız, uzaklık ve engelleri hesaba kat. Her birey her uyarana eşit tepki vermesin.

Örnek üç davranış profili kur. Bunlar yalnızca geliştirici tarafında isimlendirilsin.

| Baskın hassasiyet | Önceden okunabilen işaret | Oyuncunun çıkış yolu |
| --- | --- | --- |
| Göz teması ve dürbün | Baş eğiliyor, gaga oyuncuyu izliyor, uğultu daralıyor | Dürbünü indir, bakışı yana kaydır ve yavaşça uzaklaş |
| Uzun süre sırtını dönme ve koşma | Arkadaki adımlar sıklaşıyor, gövde doğruluyor | Dur, kısa bir bakışla kontrol et, yan adımla çekil |
| Gürültü, yakınlık ve telsiz yanıtı | Telsizde duyulan ses dağdan tekrarlanıyor, tüyler geriliyor | Yayını kes, sessizce mesafe aç, kayayı araya al |

Merak, taklit, kayıtsızlık, yanlış yöne çağırma, uyarı, ani yaklaşma, yakından inceleme ve uzaklaşma durumları birbirinden ayırt edilsin. Olağan hareket çok yavaş, ani yaklaşma fizik dışı hızda ve duruş keskin olsun. Bazen oyuncunun duruşunu gecikmeyle taklit etsinler. Bazen yamaçta olanaksız açıyla dursunlar. Hiçbir anomaliyi her karşılaşmada tekrarlama. Amaçlarını açıklama.

**Adalet kuralı** — Bakmayı ve bakmamayı aynı anda ölümcül hâle getirme. Birden çok varlık bulunsa da en az bir anlaşılır kaçınma davranışı kalsın. Görüş dışından uyarısız öldürme, oyuncunun üstüne rastgele varlık doğurma veya saldırıyı salt zar atışına bağlama.

## 6. Ses, algı ve karşılaşma sonuçları

Dört ses davranışını birlikte uygula. Kaynağı belirsiz derin uğultu, duygusu hafif yanlış insan sesi taklitleri, kuşun tizliği ile balinanın derinliğini ve insansı tınıyı birleştiren özgün çağrı, yaklaşırken rüzgârın ve çevrenin kademeli susması. Sessizlikte bedenin sesi öne çıksın. İnsan taklidinde gaga hareketsiz kalsın. Telsizden gelen kısa bir “Buradayım” daha sonra farklı yönden aynı tonlamayla duyulabilir. Sesleri mekâna yerleştir, kayalık engelleri ve vadi yankısını hesaba kat. Ani yüksek sesle korkutmaya dayanma. Özgün veya uygun lisanslı sesler kullan. Konuşma kaydı yoksa geçici sinyali çalışır hâle getir ve hangi kaydın eksik kaldığını belirt.

Psikolojik durumu gizli tut. Uzun süre izlenme, tehdit ve yakalanma etkisini artırır. Sakin aralıklar toparlanma sağlar. Önce nefes ve titreme, sonra yönü belirsiz sesler, en yüksek düzeyde kar birikintisinde kısa süre görülen sahte silüetler kullan. Yanılsamaları gerçek varlıkların hasar, algı ve ortak hafıza sisteminden ayır. Kendi başına ölüme yol açmasın, oyuncunun hareketini kilitlemesin. Uyarıların erişilebilirliği için isteğe bağlı ses altyazısı sun.

Karşılaşmanın sonucu bireysel hassasiyet, hafıza, oyuncunun tepkisi ve önceki uyarılara göre değişsin. Beş gerçek sonuç uygula.

1. Psikolojik yük artar, fiziksel yaralanma olmaz.
2. Varlık eğilir, gagası lense yaklaşır, 10–30 saniye kadar gözler. Oyuncu bakışını yönetebilir. Süreyi test için ayarlanabilir yap.
3. Varlık aniden ilgisini kaybedip uzaklaşır.
4. Bilinç kaybından sonra oyuncu başka, güvenli ve hedefe ulaşılabilen doğal bir noktada uyanır. Temel ekipmanı kaybetmez.
5. Açık bir ölümcül uyarı ve tepki fırsatından sonra doğrudan ölüm mümkündür. Son güvenli noktadan yeniden başlat. Aynı tehdidin içine geri yükleme.

## 7. İlk oynanabilir karşılaşma

Başlangıçta oyuncu görüşü açık bir sırtta olsun. Karşıda çatallı bir kaya, hedefte bir kemer ve aralarında beyaz bir çıkıntı görünsün. Rüzgâr karı soldan sağa sürüklerken çıkıntının birkaç tüyü ters yöne kıvrılsın. Oyuncu dürbünle yeterince uzun bakarsa önce baş, sonra siyah gözler ona dönsün. Rüzgâr katmanı yavaşça çekilsin. Dürbünü indirince ikinci yamaçtan kısa bir insan sesi gelsin. Oyuncu telsizi açabilir, yer değiştirebilir veya bekleyebilir. Bakışını zorla çevirme. Dürbünü hiç kullanmayan da ilerleyebilsin. İkinci karşılaşmada ilk davranışın ortak hafızaya etki ettiğini hissettir. Karşılaşmaların arasına gerçekten sakin keşif süreleri koy.

## 8. Uygulama, doğrulama ve teslim

- Önce gerçek girişler, arazi, oynanabilir rota ve bir tamamlanmış karşılaşma kur. Ardından diğer profilleri, ekipmanları, sesleri, görsel ayrıntıları ve sonuçları bağla. Her aşamada yeniden oynatılabilir bir sahne koru. Tüm bileşenleri yerleştir, sadece bağımsız betikler bırakma.
- Model, malzeme, ses, sahne ve prefab üretimi için gerekirse tekrar çalıştırılabilir bir Unity Editor aracı yaz. İkinci çalıştırma kopya nesneler üretmesin veya kullanıcı çalışmalarını silmesin. Unity kuruluysa sahneyi üret ve başlangıç sahnesi olarak doğrula. Kurulu değilse dosyaları ve kurulumu tamamla, uygun Unity sürümünde tek menü komutuyla üretecek yolu ver. Test edemediğin çıktıyı çalışıyor diye raporlama.
- Ayarlanabilir hissiyat değerlerini ve hassasiyet profillerini veri dosyalarında tut. Geliştirici modunda davranış durumu, tetikleyici, görüş hattı, ses olayı, ortak hafıza yaşı ve sonuç seçimi izlenebilsin. Beş sonucu ayrı ayrı sınamak mümkün olsun. Normal oyunda bu verileri ve toplam varlık sayısını gizle.
- Yakındakilerde tüy ayrıntısı, uzakta daha düşük ayrıntı seviyesi, makul gölge mesafesi ve sınırlı algı sorguları kullan. Kare başına gereksiz bellek tahsisinden kaçın. Test cihazında ölçmediğin FPS değerini vaat etme.
- Uygun otomatik testleri yaz ve çalıştır. İki rota da bitirilebilmeli. Kaya arkasındaki bakış tehdit üretmemeli. Koşu sesi duyulabilmeli. Hafıza aktarılmalı ve zamanla eskimeli. Birbirine zıt hassasiyetler kaçış yolunu kapatmamalı. Halüsinasyon öldürememeli. Bilinç kaybı ve ölüm sonrası ilerleme devam etmeli. Yeniden başlatma eski oturumun durumunu sıfırlamalı.
- Çalışan bir editör varsa gündüz panoraması, dürbünden ilk göz teması, yakın inceleme ve eldeki harita için oyun içi görüntü al. Referanslarla yüz oranlarını, tüy hacmini, beyaz kar üstünde okunurluğu ve dağ ölçeğini karşılaştır. Eksikleri düzeltip yeniden kontrol et.
- Sonunda Türkçe kısa bir README, çalıştırma adımları, tuşlar, test sonuçları, üretilen dosyalar, varsa oynanabilir derlemenin yolu ve doğrulanmamış noktaları ver. Kullanılan harici varlıkların kaynak ve lisanslarını kaydet. Bu referans paketini oyun derlemesine katma.
