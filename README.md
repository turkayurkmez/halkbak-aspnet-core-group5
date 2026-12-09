# ASP.NET Core Eğitim Projesi

Bu depo, ASP.NET Core eğitiminde geliştirilen ECommerce API projesini ve SOLID ile dependency injection konularını gösteren küçük demoları içerir. Projeler, işlenen konuları incelenebilir örneklerle göstermek amacıyla hazırlanmıştır.

## Proje yapısı

- [ECommerce.slnx](ECommerce/ECommerce.slnx): Çözüm dosyası.
- [ECommerce.API](ECommerce/ECommerce.API): ASP.NET Core web uygulaması.
- [ECommerce.Application](ECommerce/ECommerce.Application): Ürün/kategori/sipariş servisleri, istek/yanıt modelleri (DTO), FluentValidation doğrulayıcıları, Mapster eşleme yapılandırmaları, `AddApplication` uzantısı ve repository/Unit of Work sözleşmelerini içeren uygulama katmanı.
- [ECommerce.Domain](ECommerce/ECommerce.Domain): `IEntity` işaretleyici arayüzünü ve ürün, kategori, müşteri, sipariş varlıklarını içeren domain katmanı.
- [ECommerce.Infrastructure](ECommerce/ECommerce.Infrastructure): SQLite/EF Core `DbContext`, migration'lar, başlangıç verisi (`DbSeeder`) generic `Repository<T>`, `EFProductRepository` ve `UnitOfWork` uygulamalarını ve `AddInfrastructure` uzantısını içeren katman.
- [Demo.SOLID](Demo/Demo.SOLID): SRP, OCP, LSP ve ISP örneklerini içeren konsol uygulaması.
- [Demo.DILifeTime](Demo/Demo.DILifeTime): Singleton, Scoped ve Transient dependency injection yaşam süreleri için POC.
- [Program.cs](ECommerce/ECommerce.API/Program.cs): Uygulamanın oluşturulması, HTTP işlem hattı ve `/ping` uç noktası.
- [Middlewares](ECommerce/ECommerce.API/Middlewares): İstekleri günlüğe kaydeden ve sürelerini ölçen özel middleware sınıfları.
- [ProductsController.cs](ECommerce/ECommerce.API/Controllers/ProductsController.cs): Ürün ve mağaza bilgisi için örnek controller uç noktaları.
- [ShopOptions.cs](ECommerce/ECommerce.API/Options/ShopOptions.cs): `Shop` yapılandırma bölümünün tipli karşılığı.
- [Authorization](ECommerce/ECommerce.API/Authorization): Özel yetkilendirme gereksinimi ve handler'ı (`MinimumAgeRequirement`, `MinimumAgeHandler`).

## İşlenen konular

### 20 Kasım 2026

İncelenen commit'ler: `491a76d`–`58e1dad`.

1. **ASP.NET Core proje yapısı ve yapılandırma:** Web uygulaması ve çözüm dosyasının oluşturulması; `appsettings.json`, geliştirme ortamı ayarları ve çalıştırma profilleri.
2. **Uygulamanın başlatılması:** `WebApplication.CreateBuilder`, servislerin yapılandırılması ve `builder.Build()` ile uygulamanın oluşturulması.
3. **HTTP istek işlem hattı (pipeline):** Middleware'lerin `app.Use` ile tanımlanması, sıralanması ve isteğin `next` üzerinden sonraki adıma aktarılması.
4. **İstek ve yanıt günlüğü:** `HttpContext` ile istek metodu, yol ve yanıt durum kodunun okunması; `ILogger` ile yapılandırılmış günlükleme.
5. **İstek süresinin ölçülmesi:** `Stopwatch` kullanılarak sonraki işlem hattının tamamlanma süresinin milisaniye cinsinden ölçülmesi.
6. **Özel middleware sınıfları:** Satır içi middleware örneklerinin `RequestLoggingMiddleware` ve `RequestTimingMiddleware` sınıflarına taşınması; `UseMiddleware` ile işlem hattına eklenmesi.
7. **Minimal API uç noktası:** `MapGet` ve `Results.Ok` ile JSON yanıtı döndüren `/ping` uç noktası.

### 23 Kasım 2026

İncelenen commit'ler: `9145efd`–`2af4d58`.

1. **Merkezi hata yakalama:** `ExceptionHandlingMiddleware`, `await _next(context)` ile kendisinden sonraki middleware ve uç noktaları `try` içinde çalıştırır. İşlenmeyen bir hata oluştuğunda istek metodu ve yolu günlüğe yazılır; yanıt henüz başlamamışsa HTTP 500 ve `{"error":"Beklenmeyen bir hata meydana geldi"}` döndürülür. Yanıt başlamışsa middleware hatayı yeniden fırlatır; yeni bir hata yanıtı yazamaz. Mevcut günlükleme, exception nesnesini veya stack trace'i kaydetmez.
2. **Middleware sırası ve hata akışı:** İşlem hattında önce hata yakalama, sonra istek günlüğü ve süre ölçümü bulunur. Böylece dıştaki hata yakalayıcı sonraki adımlardaki hataları yakalayabilir. Hata fırlatıldığında günlükleme ve süre ölçümünün `await _next` sonrasındaki kodları çalışmaz; dolayısıyla bu istek için normal yanıt ve süre günlükleri oluşmaz.
3. **Controller tabanlı API:** `AddControllers()` controller servislerini ekler, `MapControllers()` uç noktaları eşler. `[Route("api/[controller]")]`, `ProductsController` için `api/products` yolunu oluşturur; `[HttpGet]` ve `[HttpGet("info")]` GET eylemlerini belirtir. O tarihte ürün uç noktası örnek bir mesaj döndürüyordu; güncel davranış aşağıda açıklanmıştır.
4. **Options pattern ve dependency injection:** `Configure<ShopOptions>(builder.Configuration.GetSection(ShopOptions.SectionName))`, `Shop` bölümünü `ShopOptions` özelliklerine bağlar. Controller, `IOptions<ShopOptions>` bağımlılığını constructor üzerinden alır ve `options.Value` ile değerlere erişir. `Program.cs` ayrıca `builder.Configuration["Shop:Currency"]` ile tek bir ayarı doğrudan okuyup günlüğe yazar.
5. **Ortama özel yapılandırma ve çalıştırma profilleri:** Genel değerler `appsettings.json` dosyasındadır; `appsettings.Development.json` veya `appsettings.Production.json` içindeki aynı anahtarlar, seçilen ortama göre bunları geçersiz kılar. `http` profili Development ortamında 5001, `http-pro` profili Production ortamında 5002 portunu kullanır. Ortam değişkenleri gibi daha yüksek öncelikli yapılandırma kaynakları bu değerleri de değiştirebilir.
6. **Dev container:** [.devcontainer/devcontainer.json](.devcontainer/devcontainer.json), .NET 10 geliştirme imajını, NuGet paketleri için volume'u, çözümün restore edilmesini ve VS Code eklentilerini tanımlar. 5001 ve 7242 portları yapılandırmada yönlendirilir; `http-pro` için 5002 gerektiğinde ayrıca yönlendirilmelidir.

### 24 Kasım 2026

İncelenen commit'ler: `6c9f047`–`c3adc68`.

1. **Katmanlı yapı ve ürün modeli:** API, Application katmanına; Application da Domain katmanına referans verir. `Product`, kimlik, ad, SKU, fiyat, stok ve kategori kimliği alanlarını içerir.
2. **Ürün servisi ve dependency injection:** `ProductService`, başlangıçta üç ürün içeren bellek içi bir liste kullanır. `AddSingleton<ProductService>()` ile uygulama boyunca aynı servis örneği kullanılır; veriler kalıcı değildir ve uygulama yeniden başladığında sıfırlanır. Servisteki `Create` metodu listeye ürün ekler, ancak bunun için henüz bir HTTP uç noktası yoktur.
3. **Ürün uç noktaları:** `GET /api/products` ürün listesini, `GET /api/products/{id}` ise eşleşen ürünü döndürür. Eşleşme yoksa servis `null` döndürür; controller özel bir 404 yanıtı oluşturmamaktadır. Metotlar asenkron imzalıdır ancak örnekte gerçek bir asenkron veri erişimi yapılmaz.
4. **OpenAPI ve Scalar:** Development ortamında OpenAPI belgesi `/openapi/v1.json` adresinde, Scalar arayüzü `/scalar/v1` adresinde sunulur. Bu uç noktalar Production ortamında eşlenmez.
5. **SOLID — Tek Sorumluluk İlkesi (SRP):** [SRP.cs](Demo/Demo.SOLID/SRP.cs), ürün oluşturma, e-posta ve ekran sorumluluklarının tek sınıfta toplanmasını, bu görevlerin ayrı sınıflara bölündüğü örnekle karşılaştırır. İşlemler açıklayıcı taslaklardır; gerçek veritabanı veya e-posta işlemi yapılmaz.
6. **SOLID — Açık/Kapalı İlkesi (OCP):** [OCP.cs](Demo/Demo.SOLID/OCP.cs) içinde `PaymentSystemAfter`, indirim hesabını müşterinin `CardType` nesnesine devreder. `Standard`, `Silver`, `Gold` ve `Premium` sırasıyla %5, %10, %15 ve %20 indirim uygular. Yeni bir kart türü, ödeme sistemindeki hesaplama kodu değiştirilmeden `CardTypes` sınıfından türetilebilir.

### 25 Kasım 2026

İncelenen commit'ler: `39988cc`–`eb4e409`.

1. **Sipariş oluşturma ve sorumlulukların ayrılması (SRP):** `POST /api/orders`, `OrdersController` üzerinden `OrderService.CreateOrder` metodunu çağırır. Servis siparişin oluşturulduğunu varsayarak `NotificationService`'i çağırır; `NotificationService` kanallara dağıtım yapar, her kanal kendi gönderim davranışını ve günlüğünü yönetir. Veritabanına gerçek kayıt yapılmaz.
2. **Bildirim kanalları (OCP ve DIP):** `NotificationService`, somut e-posta/SMS/WhatsApp sınıfları yerine `INotificationChannel` soyutlamasına bağımlıdır ve DI ile verilen kanalların tümüne sırayla bildirim gönderir. Yeni bir kanal bu sözleşmeyi uygulayıp DI kaydına eklenerek dağıtım servisi değiştirilmeden eklenebilir. Mevcut kanallar gerçek bir sağlayıcıya gönderim yapmaz; tamamlanmış görev günlüğü yazar.
3. **SOLID — Liskov'un Yerine Geçme İlkesi (LSP):** [LSP.cs](Demo/Demo.SOLID/LSP.cs), `Rectangle` ve `Square` türlerini ortak `IArea` arayüzüyle kullanır; `Square`, `Rectangle` alt sınıfı değildir. Böylece kare kenarını değiştirirken genişlik/yükseklik davranışını beklenmedik biçimde değiştiren klasik kalıtım sorunu önlenir. `Geometry.GetRectangle`, ölçü argümanlarına göre bu iki uygulamadan birini `IArea` olarak döndürür.
4. **SOLID — Arayüz Ayırma İlkesi (ISP):** [ISP.cs](Demo/Demo.SOLID/ISP.cs), temel işlemleri (`IMath`) ileri işlemlerden (`IAdvancedMath`) ayırır. `SimpleMath` yalnızca temel işlemleri uygulayarak kullanmadığı metotlara bağımlı olmaz. `ComplexMath` her iki arayüzü uygular ancak metotları şu an `NotImplementedException` fırlatır; tamamlanmış bir matematik uygulaması değildir.
5. **Fax kanalı taslağı:** `c97a73c` commit mesajındaki fax kanalı uygulaması mevcut kaynakta etkin değildir; fax kodu yorum satırına alınmıştır. Bu nedenle çalışan bildirim kanalları yalnızca e-posta, SMS ve WhatsApp'tır.

### 26 Kasım 2026

İncelenen commit'ler: `50260c1`–`483874f`.

1. **Repository sözleşmeleri ve katman ayrımı:** `IRepository<T>`, ortak listeleme, kimliğe göre getirme ve CRUD operasyonlarını tanımlar; `IProductRepository` ürün kategorisi ve fiyat aralığı sorgularıyla bu sözleşmeyi genişletir. `InMemoryProductRepository`, Infrastructure katmanında ürün repository'sinin uygulamasıdır.
2. **SOLID — Bağımlılıkların Tersine Çevrilmesi (DIP):** `ProductService`, `IProductRepository`'ye; controller'lar ise `IProductService` ve `IOrderService` arayüzlerine bağımlıdır. DI kayıtları bu soyutlamaları somut sınıflara bağlar. [DIP.cs](Demo/Demo.SOLID/DIP.cs) örneğinde de `ReportGenerator`, doğrudan `EpostaSender` oluşturmak yerine `ISender` alır.
3. **Bellek içi repository'nin mevcut durumu:** `InMemoryProductRepository` üç örnek ürünle başlar; yalnızca `ListAsync` uygulanmıştır. Kimliğe göre getirme, ekleme, güncelleme, silme ve diğer sorgular henüz `NotImplementedException` fırlatır; dolayısıyla ürün servisi uç noktalarının tamamı çalışır durumda değildir.
4. **DILifeTime POC'si:** [GuidService.cs](Demo/Demo.DILifeTime/Services/GuidService.cs), Singleton, Scoped ve Transient olarak adlandırılmış GUID sağlayıcılarını ve bu bağımlılıkları alan bir servisi tanımlar. [HomeController.cs](Demo/Demo.DILifeTime/Controllers/HomeController.cs) hem doğrudan aldığı bağımlılıkların hem `GuidService` içindeki bağımlılıkların GUID değerlerini görünüme taşır; [Index.cshtml](Demo/Demo.DILifeTime/Views/Home/Index.cshtml) bunları göstererek yaşam sürelerini karşılaştırma amacını destekler. Projenin geri kalanı bu POC kapsamına dahil değildir ve template'tir.

### 27 Kasım 2026

İncelenen commit'ler: `a67a849`–`3bf3e57`.

1. **Entity Framework Core ve SQLite:** `AppDbContext`, API'de `AddDbContext` ile yapılandırılır; bağlantı dizesi `Data Source=ecommerce.db` olarak SQLite dosyasını belirtir. Infrastructure projesi EF Core SQLite sağlayıcısını kullanır.
2. **Domain modeli ve eşlemeler:** `Product`, `Category`, `Customer`, `Order` ve `OrderItem` varlıkları eklendi. Ürün adı için zorunluluk ve 200 karakter sınırı model anotasyonlarıyla; SKU için zorunluluk ve 50 karakter sınırı ile `Price` için `decimal(18,2)` eşlemesi `AppDbContext` içinde tanımlanır. Kategori-ürün, müşteri-sipariş ve sipariş-sipariş kalemi ilişkileri navigation property'leriyle modellenir.
3. **İlk migration:** `init` migration'ı `Products`, `Category`, `Customer`, `Order` ve `OrderItem` tablolarını ve ilişkili foreign key'leri oluşturur. Migration'da sipariş kaleminin sipariş foreign key'i, `OrderItem.OrderId` yerine `OrderItem.Id` alanına bağlanmıştır; model eşlemesi düzeltilip migration yenilenmeden şema beklenen ilişkiyi kurmaz.
4. **Veritabanı kullanımının o günkü durumu:** `AppDbContext` yapılandırılmış olsa da `IProductRepository`, DI'da hâlâ `InMemoryProductRepository`'ye bağlanır. Bu nedenle ürün servisi EF Core veritabanını henüz kullanmaz; bellek içi repository'de yalnızca `ListAsync` uygulanmış, diğer operasyonlar tamamlanmamıştır.

### 30 Kasım 2026

İncelenen commit'ler: `9758c96`–`5b8af33`.

1. **Migration düzeltmesi:** `fixed_db` migration'ı tabloları çoğul adlara (`Categories`, `Customers`, `Orders`, `OrderItems`) yeniden adlandırır ve sipariş kaleminin sipariş foreign key'ini `Orders` tablosuna bağlayarak 27 Kasım'daki hatalı ilişkiyi düzeltir. `AppDbContext` bu varlıklar için `DbSet` özellikleri içerir.
2. **Başlangıç verisi (seed):** `DbSeeder.SeedData`, önce `MigrateAsync()` ile bekleyen migration'ları uygular; kategori yoksa `Elektronik`, `Giyim`, `Kitap` kategorilerini ve her birine bağlı birer ürünü ekler. `Program.cs` bunu yalnızca Development ortamında çağırır; Production'da veritabanı otomatik oluşturulmaz.
3. **EF Core repository'ye geçiş:** `IProductRepository` artık `AddScoped` ile `EFProductRepository`'ye bağlanır (`DbContext` scoped olduğu için repository de scoped olmalıdır). Ürün servisi gerçek SQLite verisini okur. `AddAsync`, `Update` ve `Remove` henüz `NotImplementedException` fırlatır; dolayısıyla yazma operasyonları tamamlanmamıştır.
4. **Sorgu teknikleri:** Okuma sorgularında `AsNoTracking()` ile değişiklik izleme kapatılır; `ListAsync`, `Include` ile kategori bilgisini de yükler (eager loading). `GetProductsByCategory` ve `GetProductsByPrice`, `Where` ile filtreler. `GetProductSummary`, **projeksiyon** ile yalnızca gerekli sütunları seçip `ProductSummary(Id, Name, Price)` kaydını döndürür.
5. **Yeni uç noktalar:** `GET /api/products/summary` ürün özetlerini, `GET /api/products/get-by-category/{id}` kategoriye göre ürünleri döndürür. Servis ve repository sözleşmelerine `GetProductSummariesAsync` ve `GetProductsWithCategory` eklendi. Eşleşme olmadığında liste boş döner; `GET /api/products/{id}` bulunamayan ürün için hâlâ özel 404 üretmez.
6. **JSON döngü yönetimi:** `Product` ↔ `Category` gezinme özellikleri döngü oluşturduğundan `ReferenceHandler.IgnoreCycles` ayarlanmıştır; döngüye neden olan referans serileştirmede `null` olarak yazılır.
7. **SQLite dosyası:** `ecommerce.db` depoya dahildir; `-shm`/`-wal` geçici dosyaları kaldırılmıştır. Veritabanı dosyasını commit etmek eğitim kolaylığı içindir, gerçek projelerde önerilmez.

### 1 Aralık 2026

İncelenen commit'ler: `338a307`–`08071e5`.

1. **Generic repository ve `IEntity`:** `Product`, `Category`, `Customer`, `Order` ve `OrderItem`, `Id` özelliğini tanımlayan `IEntity` işaretleyici arayüzünü uygular. `IRepository<T>` artık `where T : class, IEntity, new()` kısıtı ister. `Repository<T>`, `DbSet<T>` üzerinden `AddAsync`, `GetByIdAsync` (`FindAsync`), `IsExistsAsync`, `ListAsync` (`AsNoTracking`), `Update` ve `Remove` işlemlerini tüm varlıklar için tek yerde uygular.
2. **`EFProductRepository`:** `Repository<Product>` sınıfından türetilir ve yalnızca ürüne özel sorguları (`GetProductsByCategory`, `GetProductsByPrice`, `GetProductSummary`, `GetProductsWithCategory`) içerir. Daha önce `NotImplementedException` fırlatan `AddAsync`, `Update` ve `Remove` artık çalışır. Dikkat: ürün listesi artık genel `ListAsync` ile gelir ve `Include(Category)` yapılmaz; kategori bilgisi yalnızca `GetProductsWithCategory` ile yüklenir. `GetByIdAsync` de `AsNoTracking` yerine `FindAsync` kullanır.
3. **Unit of Work:** `IUnitOfWork` (`Products`, `Categories`, `Customers`, `SaveChangesAsync`) repository'leri tek `AppDbContext` örneği üzerinde toplar. `UnitOfWork.SaveChangesAsync`, `db.SaveChangesAsync()` çağırır ve `DbUpdateException` hatasını `InvalidOperationException` içine sarar; `Dispose`, `DbContext`'i serbest bırakır. Repository özellikleri sonucu alana atamadığı için her erişimde yeni repository nesnesi oluşturulur; hepsi aynı `DbContext`'i paylaştığından değişiklik takibi tutarlıdır. `Program.cs` artık `IProductRepository` yerine `IUnitOfWork` kaydını (`AddScoped`) yapar.
4. **Servislerin Unit of Work'e geçişi:** `ProductService`, `IProductRepository` yerine `IUnitOfWork` alır; yazma işlemlerinden sonra `SaveChangesAsync` çağırır. `IProductService`'e `Update(Product)` eklendi. Yeni `ICategoryService`/`CategoryService`, kategorileri `uow.Categories.ListAsync()` ile listeler.
5. **Ürün oluşturma ve doğrulama (FluentValidation):** `POST /api/products`, `CreateProductRequest(Name, Sku, Price, Stock, CategoryId)` kaydını alır. `CreateProductRequestValidator`, ad için zorunluluk ile 2–200 karakter sınırını, fiyat için `> 0`, stok için `>= 0` kuralını uygular; `AddValidatorsFromAssemblyContaining` doğrulayıcıları DI'a kaydeder. Geçersiz istekte controller, `PropertyName` ve `ErrorMessage` alanlarıyla HTTP 400 döndürür; başarıda `CreatedAtAction` ile 201 ve `Location` başlığı üretir. SKU ve `CategoryId` için henüz doğrulama kuralı yoktur.
6. **Yeni kategori uç noktası:** `GET /api/categories`, kategorileri döndürür.
7. **SQLite dosyası:** `ecommerce.db` bu commit'lerde de güncellenmiştir.

### 2 Aralık 2026

İncelenen commit'ler: `da84b3d`–`cdbc7c9`.

1. **DTO (yanıt modeli):** `GetProductsWithCategory` artık `Product` varlığı yerine `ProductWithCategoryResponse(Id, Name, Sku, Price, Stock, CategoryName)` kaydını döndürür. Böylece domain varlığı API'ye sızmaz, `Product` ↔ `Category` döngüsü yanıta yansımaz ve istemciye yalnızca gereken alanlar gider. `EFProductRepository.GetProductsByCategory`, kategori adı için `Include(p => p.Category)` kullanır.
2. **Doğrulama güçlendirildi:** Controller `ValidateAsync` kullanır. `CreateProductRequestValidator` artık `IUnitOfWork` alır; `CategoryId` için `MustAsync` ile kategorinin veritabanında var olduğunu denetler. SKU zorunludur ve `^[A-Z0-9-]{4,20}$` desenine uymalıdır (yalnızca büyük harf, rakam ve `-`; 4–20 karakter). Bu, 1 Aralık'taki "SKU ve `CategoryId` için kural yoktur" notunu geçersiz kılar.
3. **Mapster ile nesne eşleme:** Application projesine `Mapster` ve `Mapster.DependencyInjection` paketleri eklendi. `ProductService.Create`, `request.Adapt<Product>()` ile; `GetProductsWithCategory`, `products.Adapt<IReadOnlyList<ProductWithCategoryResponse>>()` ile elle yazılan atamaların yerini alır (eski kod yorum satırı olarak bırakılmıştır).
4. **Eşleme yapılandırması:** [ProductMappingConfig.cs](ECommerce/ECommerce.Application/Mapping/ProductMappingConfig.cs), `IRegister` ile varsayılan davranışın yetmediği kuralları tanımlar: `Product → ProductWithCategoryResponse` için `CategoryName`, `Category?.Name` (yoksa boş metin) değerinden gelir; `CreateProductRequest → Product` için `Id` ve `Category` yok sayılır. `OrderItem` için toplam hesabı örneği yorum satırındadır (ve içinde `Quantit` yazım hatası vardır).
5. **Mapster kaydı:** `AddApplication` içinde `RequireDestinationMemberSource(true)` ile hedefteki her üyenin kaynakta karşılığı olması zorunlu kılınır; `Scan` ile `IRegister` sınıfları bulunur, `AddMapster()` DI'a kaydedilir ve `Compile()` ile eşlemeler başlangıçta derlenip hatalar uygulama açılırken yakalanır.
6. **Servis kayıtlarının katmanlara taşınması:** `Program.cs`'teki kalabalık kayıtlar `AddApplication()` (servisler, bildirim kanalları, FluentValidation, Mapster) ve `AddInfrastructure(configuration)` (`IUnitOfWork`, SQLite `AppDbContext`) uzantı metotlarına taşındı; `Program.cs` yalnızca bu iki çağrıyı yapar.
7. **SQLite dosyası:** `ecommerce.db` bu commit'lerde de güncellenmiştir.

### 3 Aralık 2026

İncelenen commit'ler: `ba852de`–`ad4d876`.

1. **Vertical Slice paradigması:** `IProductService` üzerindeki yorum, "bir özellik = tek fonksiyon" yaklaşımından "bir özellik = birlikte çalışan birkaç nesne" yaklaşımına geçişi anlatır; servis arayüzünün zamanla şişmesi (yüzlerce fonksiyon) sorunu gerekçedir.
2. **MediatR ve CQRS:** Application projesine `MediatR` (12.5.0) eklendi; `AddApplication` içinde `RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>()` ile handler'lar kaydedilir. İstekler `IRequest<T>` uygulayan kayıtlardır (`CreateProductRequest`, `UpdateProductRequest`, `GetProductsRequest`) ve controller `IMediator.Send` ile gönderir. Özellikler `Features/Products/Commands` ve `Features/Products/Queries` klasörlerinde toplanır.
3. **Command ve Query ayrımı:** `CreateProductCommandHandler` (`ProductResponse` döner) ve `UpdateProductCommandHandler` yazma işlemlerini; `GetProductsQueryHandler` okuma işlemini yürütür. Mapster `Adapt` eşlemeleri handler'lara taşındı; `UpdateProductRequest → Product` eşlemesinde `Category` yok sayılır.
4. **Güncelleme uç noktası:** `PUT /api/products/{id}`; rota `id` değeri gövdedeki `Id` ile uyuşmazsa 400, başarılıysa 204 döner. Ürün yoksa handler genel `Exception("Ürün bulunamadı")` fırlatır. `UpdateProductRequestValidator`, oluşturma kurallarının (ad, fiyat, stok, kategori varlığı, SKU deseni) aynısını uygular.
5. **ValidationBehavior (pipeline):** `IPipelineBehavior<,>` uygulayan `ValidationBehavior`, `AddOpenBehavior` ile kaydedilir; ilgili isteğin tüm `IValidator`'larını çalıştırır, hata varsa `ValidationException` fırlatır. Böylece controller'daki elle doğrulama yorum satırına alındı. `GET` ürün listesi de artık `GetProductsRequest` ile MediatR üzerinden çalışır.
6. **SQLite dosyası:** `ecommerce.db` güncellenmiştir; ilk commit'te eklenen `-shm`/`-wal` dosyaları ikinci commit'te silinmiştir.

### 4 Aralık 2026

İncelenen commit'ler: `bc62621`–`50b6b20`.

1. **Kategori oluşturma (CQRS):** `CategoriesController.Create` (`POST`), `CreateCategoryRequest`'i MediatR'a gönderir. İstek, yanıt (`CategoryResponse`), handler ve `CreateCategoryRequestValidator` (boş olamaz, en az 2 karakter) tek `Features/Categories/Commands/CreateCategory` klasöründe, yani dikey dilim olarak tutulur. Yanıt `Created` ile döner; konum URL'i şimdilik sabit örnek adrestir (`http://demo-url.com`).
2. **Doğrulama hatalarının HTTP karşılığı:** `ExceptionHandlingMiddleware` artık `ValidationException` yakalar, hataları özellik adına göre gruplar ve `Results.ValidationProblem` ile 400 (ProblemDetails) döndürür; uyarı düzeyinde günlük yazar. Diğer hatalar 500 ve genel mesajla kalır.
3. **Kimlik doğrulama altyapısı:** `Microsoft.AspNetCore.Authentication.JwtBearer` paketi eklendi; `Program.cs` içinde `AddAuthentication(JwtBearer)`, `AddAuthorization`, `UseAuthentication` ve `UseAuthorization` yapılandırıldı. Ürün oluşturma (`POST /api/products`) `[Authorize]` ile korunur. `AddJwtBearer()` henüz token doğrulama parametreleri içermez; bu nedenle yapılandırma tamamlanmamıştır.
4. **Login özelliği:** `LoginRequest(Email, Password)` → `AuthResponse(Token, expires)` ve `LoginRequestHandler`. Kimlik bilgileri geçersizse `ArgumentException` fırlatılır. Token üretimi yapılmaz: handler sabit `"TOKEN BURADA"` metnini ve 15 dakikalık süreyi döndürür (TODO). Henüz bir controller ucu da bu isteği çağırmaz.
5. **Sahte kullanıcı servisi:** `UserService` (singleton), bellekte üç kullanıcı (Admin ve iki Customer) tutar ve `ValidateUser` ile eşleşme arar. Şifreler düz metindir; yalnızca eğitim amaçlıdır, gerçek uygulamada karma (hash) kullanılmalıdır. `User` varlığı `IEntity`'yi uygular; `Roles` sabitleri `Admin` ve `Customer`'dır.
6. **Mapster kaydı:** `AddApplication` içindeki global Mapster ayarları (`RequireDestinationMemberSource`, `Scan`, `AddMapster`, `Compile`) yorum satırına alınmıştır.
7. **SQLite dosyası:** `ecommerce.db` bu commit'lerde de güncellenmiştir.

### 7 Aralık 2026

İncelenen commit'ler: `ba69cbf`–`decdb19` (`5bc2fb4` yalnızca README güncellemesidir).

1. **JWT üretimi:** `IJWTService` / `JwtService` (scoped), `JsonWebTokenHandler` ile HMAC-SHA256 imzalı token üretir ve `AuthResponse(Token, expires)` döndürür. Token'da `iss` (`api.ecommerce`), `aud` (`client.ecommece`), 15 dakikalık geçerlilik ve `sub`, `email`, `name`, `birthdate`, `role` claim'leri bulunur. İmza anahtarı kodda sabittir; kodun kendi yorumu da bunun yalnızca eğitim amaçlı olduğunu, gerçekte kodda tutulmaması gerektiğini söyler (yapılandırma/gizli anahtar deposu kullanılmalıdır).
2. **Login gerçek token döndürür:** `LoginRequestHandler`, 4 Aralık'taki sabit `"TOKEN BURADA"` yerine `jwtService.CreateToken(user)` kullanır; geçersiz kimlik bilgisinde artık `UnauthorizedAccessException` fırlatır. Bu, 4 Aralık'taki "token üretilmez" notunu geçersiz kılar.
3. **Kayıt (register):** `RegisterRequest(Email, FullName, Password, BirthDate)` ve `RegisterRequestHandler`, isteği Mapster ile `User`'a çevirir, bellekteki `UserService.AddUser` ile ekler ve login ile aynı servisten token döndürür. İstekte rol bulunmadığından yeni kullanıcının `Roles` dizisi boştur. Kullanıcılar veritabanına değil belleğe yazılır; uygulama yeniden başlayınca kaybolur.
4. **AuthController:** `POST /api/auth/login` (200) ve `POST /api/auth/register` (201) uçları, istekleri MediatR'a gönderir. 4 Aralık'taki "hiçbir controller login'i çağırmaz" notu artık geçerli değildir.
5. **JWT doğrulama ayarları:** `AddJwtBearer` artık `TokenValidationParameters` ile issuer, audience, imza anahtarı, izinli algoritma (yalnızca HS256) ve süre doğrulamasını yapar. `MapInboundClaims = false` ile claim adları dönüştürülmeden korunur; `RoleClaimType = "role"` olduğundan `[Authorize(Roles = ...)]` token'daki `role` claim'ini kullanır.
6. **Rol bazlı yetkilendirme:** `POST /api/products` artık yalnızca `Admin` rolüne açıktır (`[Authorize(Roles = Roles.Admin)]`); önceden her doğrulanmış kullanıcı çağırabiliyordu.
7. **OpenAPI güvenlik şeması:** `BearerSecuritySchemeTransformer` belgeye `Bearer` (HTTP, JWT) şemasını ekler; `AuthorizeOperationTransformer`, `[Authorize]` taşıyan ve `[AllowAnonymous]` taşımayan uç noktalara güvenlik gereksinimi ekler. Scalar arayüzü başlığı `ECommerce API` yapılmış ve `Bearer` şeması varsayılan seçilmiştir; böylece token arayüzden girilebilir.
8. **Küçük değişiklikler:** `ECommerce.API.http` dosyasındaki ana adres `http://localhost:5001` olarak güncellendi; `ecommerce.db` yeniden commit edildi.

### 8 Aralık 2026

İncelenen commit'ler: `46fa766`–`4d6bf5d`.

1. **Policy tabanlı yetkilendirme:** `AddAuthorization` içinde iki policy tanımlandı. `Admin`, doğrulanmış kullanıcı, `role` claim'i ve `Admin` rolü ister. `PUT /api/products/{id}` artık `[Authorize(Policy = "Admin")]` ile korunur: token yoksa 401, `Customer` token'ı ile 403, `Admin` token'ı ile geçerli istekte 204 döner. `POST /api/products` ise aynı kuralı `[Authorize(Roles = Roles.Admin)]` ile ifade etmeye devam eder.
2. **Özel gereksinim ve handler (yaş sınırı):** [MinimumAgeRequirement.cs](ECommerce/ECommerce.API/Authorization/MinimumAgeRequirement.cs), `IAuthorizationRequirement` uygulayan kaydı ve `AuthorizationHandler<T>`'den türeyen `MinimumAgeHandler`'ı içerir. Handler, `birthdate` claim'inden yaşı hesaplar; güncel tarihi `TimeProvider` üzerinden alır. `POST /api/orders`, `MinimumAge18` policy'si ile korunur.
   - **Düzeltilen hata:** `46fa766` commit'inde handler, `AddSingleton<MinimumAgeHandler>()` ile yalnızca somut tipiyle kaydedilmişti. ASP.NET Core handler'ları `IAuthorizationHandler` üzerinden bulduğu için handler hiç çalışmıyor ve giriş yapmış her kullanıcı 403 alıyordu. Kayıt `AddSingleton<IAuthorizationHandler, MinimumAgeHandler>()` olarak düzeltildi; artık anonim istek 401, 18 yaş ve üzeri kullanıcı (Admin, Cansu) 200, 18 yaş altı kullanıcı (Emre) 403 alır.
3. **Bulunamayan ürün için 404:** `GET /api/products/{id}`, ürün yoksa `NotFound` ile 404 ve düz metin bir mesaj döndürür. Bu, 24 ve 30 Kasım'daki "özel 404 üretmez" notlarını geçersiz kılar.
4. **Hata middleware'inin düzenlenmesi:** `ExceptionHandlingMiddleware` tek bir `catch` bloğunda hatayı exception nesnesiyle (stack trace dahil) günlüğe yazar ve yanıtı `WriteProblemAsync` içindeki `switch` ile üretir. `ValidationException` için `Doğrulama Hatası!!!` başlıklı 400, diğer hatalar için 500 döner; ikisi de ProblemDetails biçimindedir. Eski `{"error": ...}` gövdesi artık kullanılmaz; bu, 23 Kasım'daki yanıt gövdesi notunu geçersiz kılar. Doğrulama hataları önce hata (`ERR`), ardından uyarı (`WRN`) düzeyinde olmak üzere iki kez günlüğe düşer. `UnauthorizedAccessException` ayrıca eşlenmediği için hatalı login isteği 401 yerine 500 döndürür.
5. **Serilog ile günlükleme:** API'ye `Serilog.AspNetCore` eklendi. Açılış sırasındaki günlükler için `CreateBootstrapLogger`, uygulama için `UseSerilog` kullanılır; ayarlar yapılandırmadan okunur ve `Enrich.FromLogContext` eklenir. `appsettings.json` içindeki `Logging` bölümünün yerini `Serilog` bölümü aldı: varsayılan düzey `Information`, `Microsoft` ve `System` için `Warning`.
6. **Günlük hedefleri (sink):** Konsola `[HH:mm:ss] INF mesaj` biçiminde; dosyaya ise `logs/ecommerce-.log` yoluna (çalışma klasörüne göre) compact JSON olarak yazılır. Dosyalar günlük döner ve en fazla 7 dosya saklanır. `logs/` klasörü `.gitignore` kapsamındadır. `appsettings.Development.json` ve `appsettings.Production.json` içinde kalan `Logging` bölümleri Serilog düzeylerini etkilemez.
7. **Port değişikliği:** `http` profili 5001 yerine **5011** portunu kullanır. `https` profili hâlâ 7242 ve 5001'i dinler. [devcontainer.json](.devcontainer/devcontainer.json) 5011'i `forwardPorts` listesinde içermez; gerekirse portu elle yönlendirin.
8. **SQLite dosyası:** `ecommerce.db` bu commit'lerde de güncellenmiştir.

### 9 Aralık 2026

İncelenen commit'ler: `98cad0f`–`478034f` (`80b5da0` yalnızca README güncellemesidir; `Agent host session ...` başlıklı commit'ler araç tarafından alınan ara kayıtlardır, içerik değişikliği taşımaz).

1. **Yaş sınırı handler kaydı düzeltildi:** `Program.cs` içinde `MinimumAgeHandler`, `AddSingleton<MinimumAgeHandler>()` yerine `AddSingleton<IAuthorizationHandler, MinimumAgeHandler>()` ile kaydedilir (`Microsoft.AspNetCore.Authorization` using'i eklendi). Yetkilendirme sistemi handler'ları `IAuthorizationHandler` kayıtları üzerinden bulur; yalnızca somut tipiyle kaydedilen handler hiç çağrılmaz ve `MinimumAge18` gereksinimi hiçbir zaman karşılanmazdı. Bu, 8 Aralık'ta "bilinen hata" olarak not edilen durumun çözümüdür.
2. **Sonuç:** `POST /api/orders` anonim istekte 401, 18 yaş ve üzeri kullanıcıda (Admin, Cansu) 200, 18 yaşından küçük kullanıcıda (Emre) 403 döner.
3. **Ders çıkarımı:** Özel `AuthorizationHandler<T>` yazıldığında DI kaydı mutlaka `IAuthorizationHandler` arayüzü üzerinden yapılmalıdır; yanlış kayıt derleme veya başlangıç hatası vermez; handler sessizce hiç çalışmaz ve gereksinim karşılanmadığı için herkes 403 alır.
4. **Toplu alım indirimi:** `Order.CalculateTotal()` (Domain), kalemlerin `Quantit × UnitPrice` toplamını hesaplar; siparişteki toplam adet 10 veya daha fazlaysa tutara %10 indirim (`× 0,9`) uygular. Eşik toplam adet üzerinden değerlendirilir, tek bir kalemin adedi üzerinden değil. Metot şimdilik yalnızca testlerde çağrılır; `POST /api/orders` ucu henüz kullanmaz. `OrderItem` içindeki adet özelliğinin adı `Quantit` olarak yazılmıştır (yazım hatası olabilir; testler de bu adı kullanır).
5. **Birim test projesi:** `ECommerce.UnitTests` (net10.0) çözüme (`ECommerce.slnx`) eklendi. xUnit 2.9.3, FluentAssertions 8.11.0, Moq 4.21.0, `Microsoft.NET.Test.Sdk` ve `coverlet.collector` kullanır; Domain, Application ve Infrastructure projelerine başvurur. Testler Arrange-Act-Assert düzeniyle yazılır ve test adları Türkçedir.
6. **`OrderTests`:** `CalculateTotal` için üç test: tek kalemde toplam (5 × 10 = 50), adet × fiyat çarpımı (7 × 100 = 700) ve 10 adette %10 indirim (10 × 100 → 900).
7. **`CreateProductCommandHandlerTests`:** `CreateProductCommandHandler` gerçek veritabanı olmadan test edilir; `IUnitOfWork` ve `IProductRepository` Moq ile taklit edilir. Test, geçerli istekte `ProductResponse` döndüğünü, `AddAsync`'in istekteki ad, SKU, fiyat, stok ve kategoriyle bir kez çağrıldığını ve `SaveChangesAsync`'in bir kez çağrıldığını doğrular. Testte tanımlanan `product` değişkeni kullanılmıyor.
8. **Not:** Bu testler README güncellenirken çalıştırılmadı; geliştirme ortamı kuralı gereği testler devContainer içinde koşturulmalıdır.

## Çalıştırma

Gereksinim: **.NET 10 SDK**.

Depo kökünden:

```powershell
dotnet run --project .\ECommerce\ECommerce.API\ECommerce.API.csproj --launch-profile http
```

Uygulama çalışırken başka bir terminalde:

```powershell
curl.exe http://localhost:5011/ping
```

Beklenen yanıt:

```json
{"durum":"Her şey yolunda"}
```

İstek ve süre günlükleri uygulamanın çalıştığı terminalde görülebilir. HTTP ve HTTPS adresleri [launchSettings.json](ECommerce/ECommerce.API/Properties/launchSettings.json) dosyasında tanımlıdır. [ECommerce.API.http](ECommerce/ECommerce.API/ECommerce.API.http) dosyası 5001 adresini (yalnızca `https` profili dinler) ve başlangıç şablonundan kalan, artık var olmayan `/weatherforecast` uç noktasını içerir; güncel örnek için yukarıdaki `/ping` isteğini kullanın.

### Controller ve hata işleme örnekleri

`http` profili çalışırken:

```powershell
curl.exe http://localhost:5011/api/products
curl.exe http://localhost:5011/api/products/1
curl.exe http://localhost:5011/api/products/info
curl.exe -i http://localhost:5011/error
```

İlk istek (Development'ta seed edilen) üç ürünün listesini döndürür (1 Aralık'tan itibaren kategori bilgisi yüklenmez); ikinci istek `id=1` ürününü getirir. Yeni uç noktalar:

```powershell
curl.exe http://localhost:5011/api/products/summary
curl.exe http://localhost:5011/api/products/get-by-category/1
curl.exe http://localhost:5011/api/categories
```

`get-by-category/{id}` yanıtı `ProductWithCategoryResponse` biçimindedir (`id`, `name`, `sku`, `price`, `stock`, `categoryName`).

`summary` yanıtı örneği:

```json
[{"id":1,"name":"Bluetooth Mouse","price":2000}]
```

Veritabanı, uygulama Development ortamında ilk kez çalıştığında migration ve seed ile oluşturulur.

Üçüncü isteğin varsayılan Development ayarlarıyla yanıtı:

```json
{"currency":"TRY","maxOrderItems":20,"storeName":"ECommerce [Development]"}
```

`/error` bilerek `NotImplementedException` fırlatır; hata middleware'i HTTP 500 ve ProblemDetails gövdesi döndürür. Terminalde hata günlüğünü ve başarılı isteklerdeki süre günlüklerini karşılaştırın.

Ortamın etkisini görmek için uygulamayı durdurup Production profiliyle yeniden başlatın:

```powershell
dotnet run --project .\ECommerce\ECommerce.API\ECommerce.API.csproj --launch-profile http-pro
```

Başka bir terminalde `curl.exe http://localhost:5002/api/products/info` çalıştırın. Varsayılan ayarlarda `storeName` değeri `ECommerce [Production]` olur. Bu demo uç noktası yapılandırmayı istemciye açar; gerçek uygulamalarda hassas yapılandırma değerleri yanıtlarda paylaşılmamalıdır.

### Yetkilendirme örnekleri

Örnek kullanıcılar (şifre: `Pass!123`): `admin@shop.local` (Admin), `cansu@shop.local` (Customer), `emre@shop.local` (Customer, 18 yaş altı).

Aşağıdaki komutlar PowerShell 7.3 ve sonrası içindir. Önce token alın:

```powershell
$token = (Invoke-RestMethod -Method Post http://localhost:5011/api/auth/login -ContentType 'application/json' -Body '{"email":"admin@shop.local","password":"Pass!123"}').token
```

Ardından korumalı uç noktaları çağırın:

```powershell
curl.exe -i -X POST http://localhost:5011/api/products -H "Authorization: Bearer $token" -H "Content-Type: application/json" -d '{"name":"Kulaklik","sku":"KLK-1","price":500,"stock":10,"categoryId":1}'
curl.exe -i -X POST http://localhost:5011/api/orders -H "Authorization: Bearer $token"
```

Ürün isteği geçerliyse 201, doğrulama başarısızsa (ör. var olmayan kategori ya da geçersiz SKU) 400 döner. Sipariş isteği, `Admin` ve `cansu` token'ı ile 200, `emre` token'ı ile (18 yaşından küçük olduğu için) 403 döner.

### SOLID demosu

```powershell
dotnet run --project .\Demo\Demo.SOLID\Demo.SOLID.csproj
```

Konsol uygulaması `Hello, World!` yazdıktan sonra Premium kartla 100 üzerinden hesaplanan indirimli fiyatı (`80`) gösterir.

## Günlük güncelleme

Her eğitim gününden sonra son incelenen commit'ten itibaren yeni commit'ler ve ilgili kod değişiklikleri gözden geçirilerek **İşlenen konular** bölümüne tarihli bir başlık eklenir. İlgili gün için incelenen commit aralığı da belirtilir. Mevcut günlerin kayıtları korunur; bu işlem otomatik olarak zamanlanmamıştır.
