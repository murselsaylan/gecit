# Geçit • Çevre varlıkları

Poly Haven varlıkları [CC0 1.0](https://polyhaven.com/license) kapsamındadır. Unity ham dosyaları Assets/Resources/AlpineData klasöründen içe aktarır. İndirilen yedi dosyanın sağlama toplamları kaynağın dosya listesiyle doğrulandı.

| Kaynak | Kullanım | Yerel dosyalar |
|---|---|---|
| [Snow 02](https://polyhaven.com/a/snow_02) | 2K JPG, renk, OpenGL normal ve ortam gölgeleme | Firn_Base, Firn_Normal, Firn_Occlusion |
| [Rock Face 03](https://polyhaven.com/a/rock_face_03) | 2K JPG, renk, OpenGL normal ve ortam gölgeleme | Slate_Base, Slate_Normal, Slate_Occlusion |
| [Kloofendal 48d Partly Cloudy (Pure Sky)](https://polyhaven.com/a/kloofendal_48d_partly_cloudy_puresky) | 4096 × 2048 HDR gökyüzü | Clouds.hdr |

AlpineImport.cs yalnızca bu klasörün doku içe aktarma ayarlarını yönetir. PassTerrain.shader gökyüzünü ve yüzeyleri, Spindrift.shader yüzeyden savrulan ince kar tabakasını çizer. AlpineWorld.cs yerel temas gölgelerini ve döküntü taşlarını üretir.

## Yeni dağ ve kaya geometrisi

- Relief.bytes, Mapzen [Terrain Tiles](https://registry.opendata.aws/terrain-tiles/) verisinden 28 Aralık 2026 tarihinde üretildi. 12. yakınlaştırma düzeyinde 2133–2137 ve 1454–1458 aralığındaki 25 Terrarium yükseklik karesi birleştirildi. Yatay ve düşey ölçek değiştirildi, oynanan bölüm için vadi açıldı ve güneş görünürlüğü ile çevre gölgeleri hesaplandı. Arazi gerçek bir yürüyüş rotasını temsil etmez.
- Mapzen [kaynak atıfları](https://github.com/tilezen/joerd/blob/master/docs/attribution.md). Europe terrain data produced using Copernicus data and information funded by the European Union - EU-DEM layers. United States 3DEP (formerly NED) and global GMTED2010 and SRTM terrain data courtesy of the U.S. Geological Survey.
- Crags.bytes için Poly Haven [Boulder 01](https://polyhaven.com/a/boulder_01), [Namaqualand Boulder 03](https://polyhaven.com/a/namaqualand_boulder_03), [Rock 07](https://polyhaven.com/a/rock_07) ve [Rock 09](https://polyhaven.com/a/rock_09) ağları indirildi, normalleştirildi ve iki ayrıntı düzeyine sadeleştirildi. [CC0](https://polyhaven.com/license).
- Yeni ses efektleri matematiksel olarak sentezlendi. Harici kayıt veya müzik yok.

## GEÇİT 3.0 • Boğaz

Granite.bytes, Poly Haven'ın CC0 lisanslı [Rock Face 01](https://polyhaven.com/a/rock_face_01), [Rock Face 02](https://polyhaven.com/a/rock_face_02), [Rock 09](https://polyhaven.com/a/rock_09) ve [Namaqualand Boulders 01](https://polyhaven.com/a/namaqualand_boulders_01) varlıklarından beş yüzey ağı içerir. glTF ve ikili dosyaların MD5 değerleri varlık listeleriyle karşılaştırıldı. Köşeler normalleştirildi, normal vektörleri ve üçgen indisleri saklandı. Duvarlar oyun içinde ölçeklenir ve katmanlı kaya dokusuyla kaplanır. Karşı sırt işlemsel üretilir.

Kask görüş açısı hedefi için [GoPro HERO10 Black görüş açısı tablosu](https://community.gopro.com/s/article/HERO10-Black-Digital-Lenses-FOV-Informations?language=en_US) kullanıldı. Oyun kamerası bir simülasyondur. Karşılaştırma klibinde her iki görüntü ve iki ses kaynağı Unity'den alınmıştır. Saha kaydı, harici video ve müzik kullanılmadı.

## Frekans

RX0–RX9, bu proje için yazılmış kısa Türkçe ifadelerden Windows OneCore Tolga ile yerel olarak sentezlendi. Konuşma bant sınırlaması, doyum, kesinti, parazit ve mandal sesiyle işlendi. Cry0–Cry2 üç ayrı sentetik efekt. Değişken temel frekans, düzensiz alt harmonikler, gürültü ve rezonans filtreleriyle üretildi. Harici videolardan ses, model, doku veya animasyon alınmadı. Bu hazır efektler oyuncunun mikrofon verisini içermez.
## İzler

ShowcaseTools/Ornek.raw yalnızca otomatik çekimde kullanılan sentetik Türkçe test sesidir (16 kHz, mono, 32 bit kayan nokta, 1,5 saniye). Mikrofon kaydı değildir. Normal oyunun ses kuyruğuna yüklenmez.

## Bakış

Slope0, Slope1 ve Slope2 için özgün replikler Windows OneCore Tolga ile yerel olarak sentezlendi. FFmpeg ile frekans sınırlama, kompresyon, hız ve yankı uygulandı. Uzak yürüyüşçünün kapüşonu, montu, sırt çantası ve eklemli uzuvları kodla üretilir. Kayalar mevcut gnays ağını ve taş yüzey haritalarını kullanır.

## Pus

Şist parçaları geçidin eğimine ve yürüyüş koridoruna göre prosedürel üretilir. Kar taban izi, pus, kar savruntusu ve lens değişiklikleri proje içinde yazıldı. Yeni bir üçüncü taraf görsel veya ses kaynağı eklenmedi.

## GEÇİT 6.0 · Kırağı

Kar ve taş yüzeylerinin 2K sürümleri, [Snow 02](https://polyhaven.com/a/snow_02) ve [Rock Face 03](https://polyhaven.com/a/rock_face_03) kaynaklarının 4096 × 4096 sürümleriyle güncellendi. Diffuse, nor_gl, AO ve Rough dosyalarının her biri Poly Haven dosya listesindeki MD5 ile denetlendi. [Poly Haven lisansı](https://polyhaven.com/license).

Buz için [ambientCG Ice 003](https://ambientcg.com/view?id=Ice003) paketindeki Color, NormalGL ve Roughness kullanıldı. [ambientCG lisansı](https://docs.ambientcg.com/license/). Tüm dokular AlpineData içinde. Buz sarkıtları ve kornişler çalışma sırasında üretilir. Karşı sırt profili daha önce belirtilen Relief.bytes verisinin 625. sütunundan ölçeklenir. Kayanın ayrıntılı ağı ve düşük ayrıntı düzeyleri mevcut taramalardan gelir.
