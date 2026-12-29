# GEÇİT 6.1 · Kırağı

[Windows paketi](Windows-6) · [Sesli gösterim](Gecit-Kiragi61.mp4) · [Testler](TESTLER.txt)

6.1 sürümünde tipinin başlama zamanı, süresi ve açılma aralığı değişir. Yoğun tipide yakındaki zeminin dokusu daha uzun süre görünür. [6.0 referans kaydı](Gecit-Kiragi.mp4) ile karşılaştırabilirsin.

Kırağı sürümünde basış ve rüzgâr etkili kamera, geniş açı projeksiyonu, eriyen kar, yoğun tipi ve görüşün geçici olarak açılması, 4K kar, kaya ve buz malzemeleri, kornişler ve sarkıtlar bulunur. [5.1 kaydı](Gecit-Pus.mp4) ile aynı otomatik yürüyüş kullanılır. Çekimde kamera hareketi programlıdır. Normal oyunda dürbünü oyuncu yönlendirir.

5.1 sürümünde kameranın geniş açı projeksiyonu ve pozlama geçişleri, karın ışık tepkisi, bot izleri, katmanlı kaya döküntüleri ve mesafe pusu yenilendi. [5.0 kaydı](Gecit-Bakis.mp4) aynı programlı rotayı kullanır. Tipi desenleri çekimler arasında değişebilir.

GitHub için [001](Windows-6/Gecit-Windows.zip.001), [002](Windows-6/Gecit-Windows.zip.002) ve [003](Windows-6/Gecit-Windows.zip.003) dosyalarını aynı klasöre indir. 7-Zip ile 001 dosyasını açıp Kiragi klasörünü çıkar. Yerel tek ZIP için doğrudan arşivi çıkar.

**B** tuşunu basılı tutarak koşmadığın sırada yaklaşık yedi saniye nefesini tutabilirsin. Yeniden denemeden önce tuşu bırakıp dinlen. **1** ile dürbünü seçip bir gözcüyü takip et. **2** ile pusulanı kontrol et. Ekipmanı açmak dünyayı durdurmaz.

Bakış sürümünde geriye baktığında değişen kaya ve iz düzenleri, uzak bir yürüyüşçü, yamaç sesleri ve gözcünün kaçışı var. “Arkana bakma” uyarısı önceden sentezlenmiş bir telsiz repliğidir. Kişisel taklit yalnızca iki izinle RAM'deki kısa parçalardan üretilir. [Önceki sürümün videosu](Gecit-Izler.mp4)

Geçitte duraksaman, arkana bakman ve dürbünü indirmen olay seçimini etkiler. İkinci nefes, birleşen izler, adımlarını önden alan ses, telsizde ekipman yankısı, boş yamaca dönen gözcü ve ters rüzgâr her yürüyüşte aynı sırayla gelmez. Mikrofon ve ses taklidi ayrı izinlere bağlıdır.

48 saniyelik gösterim için ShowcaseTools/Ornek.raw dosyasını derleme klasörünün üst dizinine kopyala. Gecit.exe -survey -receiver -force-d3d11 -screen-width 1280 -screen-height 720 -screen-fullscreen 0 komutu aynı üst dizindeki Quiet klasörüne 1440 kare ve stereo miks yazar. Yazılabilir bir test dizini kullan. Kamera ve olay zamanları programlıdır. Sentetik örnek bekleme süresi atlanarak kuyruğa girer.

Ani yüksek çığlıklar içerir. Arşivi çıkartıp **Kiragi/Gecit.exe** dosyasını aç. Esc menüsündeki Çığlık sürgüsü yalnızca yeni çığlıkları ve yankılarını ayarlar. Varsayılan düzey yüzde 78.

Ekipmanı aldıktan sonra alıcı kendiliğinden çağrı yakalayabilir. **4** ile telsizi seç, **sol tık** veya **E** ile mandala bas. İki basış için tuşu bırakıp tekrar bas. Sağ tık cihazı kaldırıp indirir. Telsiz hem konumunu belli edebilir hem de sesin başka bir yönden gelmesine neden olabilir. Mikrofon izni gerekmez. Dokuzuncu gün bu çağrılar ve yeni çığlıklar susar.

## GEÇİT 3.0 · Boğaz

[Yan yana karşılaştırma](Gecit-3.mp4) · [Test günlüğü](TESTLER.txt) · [Varlıklar](KAYNAKLAR.md)

Önceki kayıtlar korunur. Geçit başlangıçtaki rotanın 12. metresinde başlar. Esc menüsünde lens, sarsıntı ve hareket bulanıklığı ayarlanabilir.

## 150 metrelik karşılaştırma

Solda 7452bbb sürümünün uzatılmış çekimi, sağda Boğaz var. İlk 30 saniye Rota çekiminin yürüyüşünü tekrarlar. 60 saniyeye uzatılan aynı çekim betiği her iki sürümde de çalıştırıldı. Yaratıklar yalnızca çekimde gizlenir. Bakışlar programlıdır. Zeminde gerçek hareket kodu çalışır. Ses ilk kanalda on saniyede bir değişir. Oynatıcıda ikinci ses parçası yalnızca Rota, üçüncüsü yalnızca Boğaz'dır.

Kaydı tekrar üretmek için geliştirme derlemesinde -survey -walk -force-d3d11 -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 seçeneklerini kullan. Gorge150 klasörüne JPEG kareler ve 48 kHz float stereo miks yazılır. Kayıt süresi donanıma bağlıdır. Testte ilerleme için mikrofon gerekmez.

## Uygulama

Narrows.cs kaya duvarlarını, yarıktaki karşı yamacı ve yürünebilir sırtı kurar. FieldRecorder.cs kask rüzgârını, kumaş ve toka seslerini üretir. ActionGlass.shader ve ChestOptics.cs geniş açıyı ve pozlamayı yönetir. Yol çevresindeki kar ağı 25 cm aralıkla örneklenir. Sekiz özel shader UniversalPipeline etiketli. Kamera geçişi ve Forge derleyicisi de URP kullanır. HDRP'ye taşınmış bir eşdeğer sahnenin performansı ölçülmedi.

## Önceki çekimler
[30 saniyelik yürüyüş](Gecit-Rota.mp4) · [Önceki stereo çekim](Gecit-Siluet.mp4) · [Testler](TESTLER.txt)

Önceki kayıtlar aynı konumda kalır. Esc menüsündeki Lens ve Sarsıntı ayarlarıyla görüntüyü düzenleyebilirsin.

## Rota

Kask kamerası ayak basışlarını, rüzgârı, eğimi, baş dönüşünü ve ani yavaşlamaları izler. Hareket bulanıklığı başlangıçta açık. Lens ayarı damlaları, kenar buzlanmasını, nefes buğusunu ve sensör efektlerini de kontrol eder. Gölgede görüntü gürültüsü artar. Görüntü efektleri gerçek bir cihaz profiline göre kalibre edilmedi.

Çekim için -survey -walk -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 kullanılır. TraverseB klasörüne 900 kare ile oyun sesi yazılır. Yaratıklar bu kamera testinde gizlenir. Yürüyüş ve bakış yönleri programlıdır. Normal oyunda karşılaşmalar açıktır.

## Siluet

Rüzgâr ağız hizasında çıkan buharı sürükler. Yerde kamera alın hizasındadır. Lens kenarında kırılma, hızlı dönüşlerde satır kayması ve kısa iz oluşur. Tipide uzaktaki gözcü kayanın kenarından bakıp geri çekilebilir. Ses taklidi sırasında yakında uygun bir yaratık varsa ses başını izler. Mikrofon ve geçici ses taklidi ayrı izinlere bağlıdır, başlangıçta kapalıdır.

Geliştirici çekimi için -survey -helmet ile 1280 × 720 pencere ve aşağıdaki Ornek.raw test girdisi kullanılır. Helmet dizisine görüntü ve stereo oyun sesi çıkar. Kamera rotası ve iki taklit anı programlıdır. Normal oyundaki bekleme süresi bu çekimde atlanır. Kişisel ses kullanılmaz.

## Görüş ve kaya ayrıntısı

Yerdeki kameranın uzak çizim düzlemi 196 metreye indirildi. 95–145 metre arasında görüş kademeli kapanır. Uçuş sırasında uzun menzilli kamera korunur. Kayaların en yakın ayrıntı katmanında üçgenler dörde bölünür. Damarlar, ince yüzey normalleri, çatlaklar ve kar tutan yüzeyler mesafeye göre işlenir. Mevcut lisanslı taramalar kullanıldı.

## Kamera

URP Render Graph üzerinde özel geniş açı dönüşümü, kenara bağlı keskinlik, ışığa göre değişen parlama ve dönüşte satır kayması uygulandı. Kamera göğsün adımlara ve bakışa gecikmeli tepkisini izler. Parlaklık 32 × 18 örnek üzerinden, arayüz çizilmeden önce okunur. GPU okuması yoksa ışık ve gölge tahmini kullanılır. Dürbün kendi optiğini kullanır.

Kadraj için [GoPro sensör ve görüş açısı açıklaması](https://gopro.com/en/us/news/hero11-black-guide-to-new-sensor) ve [karlı arazide kamera konumlandırma rehberi](https://gopro.com/en/us/news/how-to-use-gopro-as-a-skiing-and-snowboarding-camera) incelendi. Bu yaklaşım belirli bir fiziksel lensin kalibrasyonunu taklit etmez.

## Ses ve çevre

İki yeni olayda kayaya bakma, telsiz kullanma ve izin verilmişse mikrofon düzeyi sesin yerini veya karakterini değiştirir. Karın altındaki hareket kaldırıldı. Kayadan kopan 17 küçük taş eğime göre farklı yüksekliklerde kara düşer. Ayrı bir olayda sağdan ve soldan gelen boğuk seslere kısa bir sessizlik ve yakından duyulan nefes karşılık verir. Tipi yerde sürekli sürer. Görüş şiddetli hamlelerde daha da düşer. Olaylar doğrudan zarar vermez. [Gizem Şimşek Kaya’nın sahne analizi](https://dergipark.org.tr/en/download/article-file/3975485#page=14) ve [Dabbe ile Siccin üzerine ses araştırması](https://dergipark.org.tr/tr/pub/etnomuzikoloji/article/2074877) incelendi. Film sesleri kullanılmadı.

Çekimi üretmek için Rota/Gecit.exe -survey -field -force-d3d11 -screen-width 1280 -screen-height 720 -screen-fullscreen 0 kullanılır. Bu test Cliff klasörüne kareleri ve Unity stereo miksini yazar. İlk bölüm Tanık videosunun yürüyüş rotasını tekrarlar. Bakış yönleri ve iki olayın başlama anları test için programlıdır. Kamera normal oyundaki ayarları kullanır. Mikrofon kapalıdır.

## Karşılaşmalar

Kayadan çıkan varlık sabit bakışını bir süre korur. Boyun ve baş farklı zamanlarda döner. Boğuk sesin geldiği taraf ile baktığın yer çelişebilir. Bakışını çevirmen yaratığa hareket fırsatı verir. Duyabildiği bir karşılık ilgisini artırır. Sessizlik ona geri çekilme fırsatı verir. Geri çekilen gözlemci görüş veya ses üzerinden tekrar iz sürebilir. İlk günlerde mesafe korunur. Yakın hamle çekimi daha ileri bir günü gösterir. Dev yaratık yok.

## Önceki Tanık sürümünde görüntü ve ses

Kamera başın dönüşünü izler. Gövde gecikmeli döner. Pozlama merkezi görüş alanındaki üç gölge örneği ve ışığa bakış açısıyla tahmin edilir. Donanımdan ölçülen kamera pozlaması değildir. Esc menüsünden lens, sarsıntı ve hareket bulanıklığını ayarlayabilirsin.

Yerdeki kar, havadaki savruntu ve ses için kaya konumlarından iki yönlü bir rüzgâr haritası hesaplanır. Kayaların kenarındaki türbülans ve arkasındaki korunak yaklaşık değerlerdir. Uzakta yoğunlaşan pus, alçak vadi tabakası ve nefes buharı ayrı işlenir. Ön uzuvlar hareketli tüylerle örtülür. Sert dönüşlerde lifler kesişebilir.

Çekimde senaryolu test konumları, dürbün, normal oyun kamerası ve yakın takip kadrajları birlikte kullanılır. Unity AudioRenderer ile oluşturulan stereo ses oyundandır. Telsizde kullanılan Türkçe cümle sentetik bir test girdisidir. Gerçek mikrofon kapalıdır. Geliştirici çekimi için -survey -massif seçenekleri, 1280 × 720 pencere ve yürütülebilir dizinin üstünde Ornek.raw adlı 1,5 saniyelik 16 kHz mono float32 sentetik örnek gerekir. Kayıt, normal oyunda çalışmaz.

## Tasarım araştırması

Türk korku sinemasında kişisel kamerayla tanıklık ve bozulmuş insan sesinin katmanları araştırıldı. [Dabbe serisindeki buluntu film estetiği](https://dergipark.org.tr/tr/pub/imdergi/article/1918012) ve [Dabbe, Siccin ve The Nun üzerine ses incelemesi](https://dergipark.org.tr/en/download/article-file/6616511#page=22) tasarıma yön verdi. [Türk korku sinemasında temalar](https://dergipark.org.tr/en/download/article-file/2348512#page=6) ve [yapım örnekleri](https://dergipark.org.tr/tr/download/article-file/3396047#page=10) tarandı. Bu çalışma türdeki tüm filmlerin eksiksiz incelemesi değildir.

[16 oyun içi görüntü](Galeri.html) · [Kesintisiz gözlem çekimi](Sirt.mp4) · [Test dökümü](TESTLER.txt) · [Kaynaklar ve lisanslar](KAYNAKLAR.md)

## Firn sürümü

Yaratığın gövde tabanı zemindeki üçgenlerin yüksekliğini izler. Tüylerin karla buluştuğu bölgede rüzgâr etkisi azalır. Gölge ve renk geçişlerinde aynı tüy hareketi kullanılır. Boyun gövdenin yatışını dengelerken bakış gecikmeli döner. Yaratık kayadan çıkıp yürüyerek geri çekilir. Başını çevirmek artık onu başka bir yamaca taşımaz. Uçaktan görülebilecek uzak figür gerçek yükseklik ağına sabitlendi. Yüksek streste bir anda beliren görsel kopya yerine çevresel sesler kullanılır.

Gecit.exe -survey -take -screen-width 1280 -screen-height 720 -screen-fullscreen 0 komutu sabit, dar görüş açılı test kamerasıyla 24 kare/sn hızında 264 kare üretir. Karakterin rotasını oyun belirler. Normal oyuncu kamerasında bu çekim açısı kullanılmaz. Doğrulama günlüğünde gövde tabanının zemine uzaklığı ve 50 milisaniyelik en büyük yatay adım da yer alır. Bu ölçüm her bir tüy ucunun ayrı ayrı zemine temasını doğrulamaz.

## Gerilim ve tempo

Pressure.cs hareket, bekleme, telsiz ve bakış yönüne göre dört farklı olay dizisi seçer. Bunlar tek başlarına hasar vermez. Dokuzuncu günde bu olaylar susar. VoiceQueue.cs geçici taklit sırasını yönetir. Esc menüsünde iki ses seçeneği de başlangıçta kapalıdır. Giriş reddedilirse mikrofon gerektirmeyen olaylar devam eder.

## Takip ve ortam güncellemesi

Yaratığı kısa süre göz ucunda tutmak yaklaşmasını kesebilir. Uzun süre doğrudan bakmak riski artırır. Görüş hattını bir kaya arkasında kesip çömelerek uzaklaşırsan varlık son bildiği yeri araştırır. İz soğuduğunda yeniden hareket etmesi için yeni bir ipucu gerekir. İlk iki günde zorunlu yüz yüze temas yok. Önceki sürümün kayıt dosyası yüklenebilir.

Rüzgâr bazen yakında bir tehdit yokken de hafifler. Arkadan gelen ikinci adım dizisi yürüyüş temposunu izler. Sesi aramak için döndüğünde kaynak seninle dönmez. Bunlar çevresel olaylardır ve yapay zekâya konum bildirmez.

## Oynanış

- Uçuş 72 saniye sürer. Fareyle bak. Geçmek için boşluk tuşunu bir saniye basılı tut.
- Karda uyandığında turuncu çantanın yanında E'ye bas. J ile günün hedefini ve kuzey yönünde kalan mesafeyi gör. İlk gün kuzeye devam etmen yeterli. Çığlık gibi güçlü bir ses çıkardıysan sesin çıktığı yerden sessizce ayrıl.
- WASD ile hareket et. Sol Shift koşar ve yukarıdaki ekipmanı indirir. Aktif telsiz yayını sırasında koşu devre dışıdır. Ctrl çömelir. Düz zeminde tam kondisyonla hedef hızlar yürüyüşte 2,72 m/sn ve koşuda 6,35 m/sn. Dinlenmek için dur. Buzda kayma ve yokuşta yorgunluk artar.
- 1 dürbün, 2 pusula, 3 harita, 4 telsiz, 5 ilk yardım, 6 ip. Sağ tuş kaldırır veya indirir. Sol tuş veya E kullanır. Tekerlek dürbün büyütmesini değiştirir. Batı yamacında kayaya yaklaşıp 6 ve E ile ip bağla. Tekrar E ile çöz.
- Her yeni gün aynı gündüz ışığında başlar. Çantayı aldığında ve gün değiştiğinde otomatik kayıt yapılır. Esc menüsünde elle kaydedebilirsin. Yeniden açarken kaydı yükleyebilir veya yeni bir sefer seçebilirsin. Yeni seferde çantayı almak önceki kayıt noktasının üzerine yazar.
- Son hedef kuzey sırtıdır. Sonrasında serbest keşif açık kalır. Kazanın nedeni, yolcuların akıbeti, varlıkların amacı ve final belirlenmedi.

## Ses ve gizlilik

Mikrofon gerekmiyor. Esc > Mikrofon ve gizlilik bölümündeki iki tercih kapalı başlar. Mikrofonu etkinleştirdiğinde kar üzerindeki ilk iki saniye sessiz kal. Giriş düzeyi, ortam tabanı, ani yükseliş ve süre kullanılır. Sınıflar kelime tanımaz. Giriş yoksa hareket, ekipman ve telsizle ilerleyebilirsin.

İkinci izni verirsen yerel bellekte en çok dört adet 1,5 saniyelik bölüm bekler. Her biri en erken 60 saniye sonra, yönü, perdesi, duraklamaları ve yankısı değiştirilerek bir kez çalınır. Yeterli konuşma olduğunda taklitler arasında en az 14 saniye bırakılır. 175 saniyede kullanılmayan parçalar silinir. Çalma sırasında giriş göz ardı edilir. Duraklatma, odak kaybı ve kapanışta mikrofon ve geçici tamponlar temizlenir. İzinler ve ses parçaları kayıt dosyasına yazılmaz. Kulaklık önerilir.

## Unity projesi

Unity 6000.3.27f1 ve URP 17.3.0 kullanıldı. Gecit klasörünü Unity Hub ile aç. Assets/Gecit.unity sahnesindeki Pass bileşeni sistemleri başlatır. Geçit > Windows komutu mantık kontrollerini ve derlemeyi çalıştırır. GECIT_BUILD ortam değişkeni çıktıyı belirler. Varsayılan çıktı Windows/Gecit.exe olur.

| Dosya | İşlev |
| --- | --- |
| Game.cs, Panel.cs | Girişler, ekipman, kamera, lens ve duraklatma |
| Hunt.cs, Mind.cs, Pursuit.cs | İşitme, hafıza, av, sonuçlar ve yakın animasyon |
| VoiceInput.cs | İzinler, kalibrasyon, düzey ayrımı ve ses taklidi |
| Days.cs, ExpeditionRules.cs, Resources/Sefer.asset | Gün hedefleri, baskı, kayıt ve kalite |
| CrashSequence.cs, CabinAudio.cs | Uçuş, kabin, çarpışma, sesler ve enkaz |
| Pass.cs, IceTunnel.cs, Resources/PassTerrain.shader | Arazi, buz, geçit ve yüzey ışığı |
| Anomalies.cs, Resources/Alpine.shader | Olay zamanlaması, tüy ve malzeme ayrıntıları |
| Editor/Forge.cs, Trial.cs, Verify.cs | Derleme, çalışma zamanı testleri ve çekimler |

F8 tanılama ekranını açar. F1–F5 sonuçları doğrudan çağırır. Normal akışta bu tuşlar gerekmez. Gecit.exe -survey -force-d3d11 -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 ile otomatik kontrolleri başlat. Pencereyi açık bırak. Ekran görüntüleri yürütülebilir klasörünün bir üstüne yazılır. Testler ayrı bir kayıt kullanır ve oyunu kapatır. -rushclip seçeneği yaklaşma animasyonunu 30 kare/sn PNG dizisi olarak kaydeder.

## Görsel inceleme ve sınırlar

8598 oturuş ve örtülü dizler, 8599 baş eğimi, 8600 rüzgârda profil, 8601 güneşte sıcak beyazlar, 8602 ince tam boy silüet, 8603 koyu kayada kontur, 8604 yakın bakış ve gaga için incelendi. Referanslar oyuna dahil edilmedi. Tekrar çekimlerde kabin görüşü, enkazın kar üzerindeki yüksekliği, buz damarları ve sarkıt bağlantıları düzeltildi. Lifler özellikle yakında şerit gibi görünebiliyor. Kabin, enkaz, el ve ekipmanlar stilize kalıyor.

Günler tek geçitte hedeflere bağlı kısa aşamalardır. Gün testi hedef koşullarını sahneleyerek kayıt/yükleme yapar. İki rota hareket testi tehditleri içermez. Yaklaşma klibi animasyon kontrolüdür. Fiziksel mikrofon, işletim sistemi izin penceresi, gerçekten konuşan oyuncunun kendi sesini tanıması, on günün kesintisiz insan oynanışı ve farklı donanımlar ayrıca denenmelidir. İp mesafe kısıtı kullanır. Kar izleri görsel etkilerdir. Hacimsel bulut, arazi akışı, sinematik yüz animasyonu ve tam fiziksel uçak parçalanması tamamlanmadı.

## Önceki sürümün ölçümü

Son çalıştırmada 76 PASS satırı kaydedildi. Bu sayıya performans örneği ve ayrı ayrı denenen sentetik ses düzeyleri de dahildir. İlk karşılaşma yürüyüş simülasyonunda öldürmeden geri çekilme ile sonuçlandı. Ortak ses konumu ve son duyulan noktayı arama testleri geçti. Rota testleri 712,25 ve 784,5 saniye simüle etti.

RTX 3050 Laptop, Direct3D 11, pencere modunda 1920 × 1080. Başlangıçtaki 120 karelik örnekte 75 FPS sınırında ortalama 75,0 FPS ölçüldü. Unity 239 MiB ayrılmış ve 334 MiB rezerve edilmiş bellek bildirdi. Bunlar toplam süreç belleğini veya ekran kartı belleğini göstermez. RTX 3060 ve bütün oyun boyunca kare süreleri ölçülmedi.

## Mesafe ve görüş testi

İlk geçişte yapay zekâ, yürüyen ve çevresine bakan oyuncu simülasyonuna tepki verir. Önceki yakın planlar ve koşu klibi animasyon örnekleridir. Yeni sürümde ilk günün akışını temsil etmezler. Test dökümündeki mesafeler yatay düzlemde gövde merkezleri arasındadır. İki varlık aynı hedefe saniyede 26 metre hızla yönlendirilerek çakışma ve yol kesişimi sınanır. Tek test her arazi birleşimini kapsamaz.

## Firn hareket ölçümü

Otomatik hareket denemesinde kısa ve uzun güzergâhın yürüyüş süreleri sırasıyla 425 ve 454,6 saniye, koşu tuşu basılıyken 244,8 ve 271,75 saniye oldu. Önceki yürüyüş süreleri 712,25 ve 784,5 saniyeydi. Karşılaşmalar, hedef etkileşimleri ve açılış bu sürelerin dışındadır. Ses sırası sentetik parçalarla sınandı. Fiziksel mikrofon kullanılmadı.

## Tanık ölçümü

Unity 6000.3.27f1, Windows, Direct3D 11 ve RTX 3050 Laptop ile derleme, oynatıcı ve sesli çekim kayıtlarında toplam 107 PASS satırı var. İlk gözlemden yürüyerek geçişte en kısa yatay uzaklık 26,07 m oldu. Yakın çekim için 6. günün uyarı davranışı ayrıca tetiklendi. Aynı 120 karelik başlangıç örneği 1080p pencerede video kodlanırken 43,2 FPS, kodlama bittikten sonra 74,9 FPS verdi. İkinci koşuda Unity 247 MiB ayrılmış ve 336 MiB rezerve edilmiş bellek bildirdi. Bu değerler tüm oyun süresini, VRAM tüketimini veya RTX 3060 performansını ölçmez.
