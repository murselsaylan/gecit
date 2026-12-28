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
