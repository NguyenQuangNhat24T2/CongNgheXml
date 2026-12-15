using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;
using GrowViet.Data;
using GrowViet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrowViet.Controllers
{
    [Route("api/xml")]
    [ApiController]
    public class XmlController : ControllerBase
    {
        private readonly GrowVietDbContext _context;
        private readonly IWebHostEnvironment _env;

        private const string DefaultFoodImageUrl =
            "https://images.unsplash.com/photo-1490645935967-10de6ba17061?auto=format&fit=crop&w=500&q=60";

        public XmlController(GrowVietDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private string GetXmlDataDirectory()
        {
            var rootPath = Path.Combine(_env.ContentRootPath, "XmlData");
            if (Directory.Exists(rootPath))
            {
                return rootPath;
            }

            var basePath = Path.Combine(AppContext.BaseDirectory, "XmlData");
            if (Directory.Exists(basePath))
            {
                return basePath;
            }

            Directory.CreateDirectory(rootPath);
            return rootPath;
        }

        private static byte[] SerializeXDocument(XDocument doc)
        {
            var settings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                Indent = true,
                IndentChars = "  "
            };

            using var ms = new MemoryStream();
            using (var writer = XmlWriter.Create(ms, settings))
            {
                doc.Save(writer);
            }
            return ms.ToArray();
        }

        private static XElement BuildFoodElement(Food f) =>
            new("MonAn",
                new XElement("MaMon", f.Id),
                new XElement("TenMon", f.Name),
                new XElement("DanhMuc", f.Category?.Name ?? "Healthy"),
                new XElement("GiaBan", f.Price.ToString("0.##", CultureInfo.InvariantCulture)),
                new XElement("Calories", Math.Clamp((int)Math.Round(f.Calories), 10, 3000)),
                new XElement("Protein", Math.Max(0, Math.Round(f.Protein, 2)).ToString("0.##", CultureInfo.InvariantCulture)),
                new XElement("Carbs", Math.Max(0, Math.Round(f.Carbs, 2)).ToString("0.##", CultureInfo.InvariantCulture)),
                new XElement("Fat", Math.Max(0, Math.Round(f.Fat, 2)).ToString("0.##", CultureInfo.InvariantCulture)),
                new XElement("MoTa", f.Description ?? string.Empty)
            );

        private async Task<XDocument> BuildMenuXDocumentAsync()
        {
            var foods = await _context.Foods
                .Include(f => f.Category)
                .AsNoTracking()
                .OrderBy(f => f.Id)
                .ToListAsync();

            return new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("ThucDonNutriBite",
                    new XAttribute("NgayXuat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                    new XAttribute("TongSoMon", foods.Count),
                    foods.Select(BuildFoodElement)
                )
            );
        }

        private async Task<string> EnsureLatestMenuXmlAsync()
        {
            var xmlDir = GetXmlDataDirectory();
            var latestPath = Path.Combine(xmlDir, "thucdon_latest.xml");

            bool needsRefresh = !System.IO.File.Exists(latestPath);
            if (!needsRefresh)
            {
                var fileLastWriteUtc = System.IO.File.GetLastWriteTimeUtc(latestPath);
                var dbCount = await _context.Foods.AsNoTracking().CountAsync();
                var latestDbChange = await _context.Foods
                    .AsNoTracking()
                    .Select(f => f.UpdatedAt ?? f.CreatedAt)
                    .OrderByDescending(d => d)
                    .FirstOrDefaultAsync();

                var existingDoc = XDocument.Load(latestPath);
                int xmlCount = existingDoc.Root?.Elements("MonAn").Count() ?? -1;

                if (xmlCount != dbCount || latestDbChange > fileLastWriteUtc)
                {
                    needsRefresh = true;
                }
            }

            if (needsRefresh)
            {
                var doc = await BuildMenuXDocumentAsync();
                var xmlBytes = SerializeXDocument(doc);
                await System.IO.File.WriteAllBytesAsync(latestPath, xmlBytes);
            }

            return latestPath;
        }

        private async Task<XDocument?> BuildOrderXDocumentAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Food)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return null;
            }

            string deliveryAddress = "Nhận tại cửa hàng";
            if (order.DeliveryAddressId.HasValue)
            {
                var addr = await _context.Addresses
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == order.DeliveryAddressId.Value);

                if (addr != null)
                {
                    deliveryAddress = string.Join(", ",
                        new[] { addr.Street, addr.Ward, addr.District, addr.City }
                            .Where(s => !string.IsNullOrWhiteSpace(s)));
                }
            }

            var details = order.OrderDetails?.ToList() ?? new List<OrderDetail>();
            double totalCalories = details.Sum(d => d.Quantity * (d.Food?.Calories ?? 0));
            double totalProtein = details.Sum(d => d.Quantity * (d.Food?.Protein ?? 0));
            double totalCarbs = details.Sum(d => d.Quantity * (d.Food?.Carbs ?? 0));
            double totalFat = details.Sum(d => d.Quantity * (d.Food?.Fat ?? 0));

            return new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("HoaDonNutriBite",
                    new XElement("MaDonHang", $"DH{order.Id:D5}"),
                    new XElement("NgayDat", order.OrderDate.ToLocalTime().ToString("dd/MM/yyyy HH:mm")),
                    new XElement("LoaiDon", order.OrderType ?? "Delivery"),
                    new XElement("TrangThaiDon", order.OrderStatus ?? "Pending"),
                    new XElement("TrangThaiThanhToan", order.PaymentStatus ?? "Pending"),
                    new XElement("GhiChu", order.Note ?? string.Empty),
                    new XElement("TongTien", order.TotalAmount.ToString("0.##", CultureInfo.InvariantCulture)),
                    new XElement("KhachHang",
                        new XElement("HoTen", order.User?.FullName ?? "Khách vãng lai"),
                        new XElement("SoDienThoai", order.User?.Phone ?? string.Empty),
                        new XElement("Email", order.User?.Email ?? string.Empty),
                        new XElement("DiaChiGiao", deliveryAddress)
                    ),
                    new XElement("ChiTietMonAn",
                        details.Select(d => new XElement("MonAn",
                            new XElement("TenMon", d.Food?.Name ?? $"Món #{d.FoodId}"),
                            new XElement("SoLuong", d.Quantity),
                            new XElement("DonGia", d.UnitPrice.ToString("0.##", CultureInfo.InvariantCulture)),
                            new XElement("ThanhTien", d.SubTotal.ToString("0.##", CultureInfo.InvariantCulture)),
                            new XElement("TongCalories", Math.Round(d.Quantity * (d.Food?.Calories ?? 0), 0)
                                .ToString("0", CultureInfo.InvariantCulture))
                        ))
                    ),
                    new XElement("TongDinhDuong",
                        new XElement("Calories", Math.Round(totalCalories, 0).ToString("0", CultureInfo.InvariantCulture)),
                        new XElement("Protein", Math.Round(totalProtein, 1).ToString("0.#", CultureInfo.InvariantCulture)),
                        new XElement("Carbs", Math.Round(totalCarbs, 1).ToString("0.#", CultureInfo.InvariantCulture)),
                        new XElement("Fat", Math.Round(totalFat, 1).ToString("0.#", CultureInfo.InvariantCulture))
                    )
                )
            );
        }

        private string TransformWithXslt(XDocument doc, string xsltFileName)
        {
            var xsltPath = Path.Combine(GetXmlDataDirectory(), xsltFileName);
            if (!System.IO.File.Exists(xsltPath))
            {
                throw new FileNotFoundException($"Không tìm thấy tệp XSLT: {xsltPath}");
            }

            var xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            using var xmlReader = doc.CreateReader();
            using var sw = new StringWriter();
            xslt.Transform(xmlReader, null, sw);
            return sw.ToString();
        }

        /// <summary>
        /// Endpoint 1: Xuất toàn bộ thực đơn từ SQL Server ra XML chuẩn thucdon.xsd,
        /// đồng thời lưu bản mới nhất tại XmlData/thucdon_latest.xml.
        /// </summary>
        [HttpGet("export-menu")]
        public async Task<IActionResult> ExportMenu()
        {
            var doc = await BuildMenuXDocumentAsync();
            var xmlBytes = SerializeXDocument(doc);

            // Lưu bản mới nhất phục vụ truy vấn XPath ở các phần tiếp theo
            var xmlDir = GetXmlDataDirectory();
            var latestPath = Path.Combine(xmlDir, "thucdon_latest.xml");
            await System.IO.File.WriteAllBytesAsync(latestPath, xmlBytes);

            return File(xmlBytes, "application/xml", "thucdon_nutribite.xml");
        }

        /// <summary>
        /// Endpoint 2: Xuất chi tiết đơn hàng theo orderId ra XML khớp với XmlData/hoadon.xslt.
        /// </summary>
        [HttpGet("export-order/{orderId:int}")]
        public async Task<IActionResult> ExportOrder(int orderId)
        {
            var doc = await BuildOrderXDocumentAsync(orderId);
            if (doc == null)
            {
                return NotFound(new { message = $"Không tìm thấy đơn hàng #{orderId}." });
            }

            var xmlBytes = SerializeXDocument(doc);
            return File(xmlBytes, "application/xml", $"hoadon_DH{orderId}.xml");
        }

        /// <summary>
        /// Endpoint 3: Nhập thực đơn từ file XML, kiểm định nghiêm ngặt bằng XSD (XmlData/thucdon.xsd).
        /// </summary>
        [HttpPost("import-menu")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportMenu(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new
                {
                    message = "Vui lòng chọn tệp XML để tải lên.",
                    errors = new[] { new { line = 0, column = 0, severity = "Error", detail = "Tệp tải lên rỗng hoặc chưa được chọn." } }
                });
            }

            var xsdPath = Path.Combine(GetXmlDataDirectory(), "thucdon.xsd");
            if (!System.IO.File.Exists(xsdPath))
            {
                return StatusCode(500, new { message = $"Không tìm thấy tệp lược đồ XSD tại: {xsdPath}" });
            }

            // Đọc toàn bộ nội dung file vào MemoryStream để vừa validate vừa parse
            using var buffer = new MemoryStream();
            await file.CopyToAsync(buffer);
            buffer.Position = 0;

            var validationErrors = new List<object>();
            var schemaSet = new XmlSchemaSet();
            schemaSet.Add(string.Empty, xsdPath);

            var readerSettings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemaSet,
                ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings
            };

            readerSettings.ValidationEventHandler += (_, args) =>
            {
                validationErrors.Add(new
                {
                    line = args.Exception?.LineNumber ?? 0,
                    column = args.Exception?.LinePosition ?? 0,
                    severity = args.Severity.ToString(),
                    detail = args.Message
                });
            };

            try
            {
                using var reader = XmlReader.Create(buffer, readerSettings);
                while (reader.Read()) { }
            }
            catch (XmlException ex)
            {
                validationErrors.Add(new
                {
                    line = ex.LineNumber,
                    column = ex.LinePosition,
                    severity = "FatalError",
                    detail = $"Lỗi cú pháp XML: {ex.Message}"
                });
            }

            if (validationErrors.Count > 0)
            {
                return BadRequest(new
                {
                    message = $"File XML không hợp lệ ({validationErrors.Count} lỗi kiểm định XSD).",
                    errors = validationErrors
                });
            }

            // Hợp lệ 100% -> Parse và lưu vào SQL Server
            buffer.Position = 0;
            var doc = XDocument.Load(buffer);
            var monAnElements = doc.Root?.Elements("MonAn").ToList() ?? new List<XElement>();

            var categories = await _context.FoodCategories.AsNoTracking().ToListAsync();
            if (categories.Count == 0)
            {
                return BadRequest(new { message = "Hệ thống chưa có danh mục món ăn nào trong cơ sở dữ liệu." });
            }

            int defaultCategoryId = categories[0].Id;
            var newFoods = new List<Food>();

            foreach (var el in monAnElements)
            {
                var tenMon = el.Element("TenMon")?.Value.Trim() ?? string.Empty;
                var danhMuc = el.Element("DanhMuc")?.Value.Trim() ?? string.Empty;
                var giaBan = decimal.Parse(el.Element("GiaBan")!.Value, CultureInfo.InvariantCulture);
                var calories = double.Parse(el.Element("Calories")!.Value, CultureInfo.InvariantCulture);
                var protein = double.Parse(el.Element("Protein")!.Value, CultureInfo.InvariantCulture);
                var carbs = double.Parse(el.Element("Carbs")!.Value, CultureInfo.InvariantCulture);
                var fat = double.Parse(el.Element("Fat")!.Value, CultureInfo.InvariantCulture);
                var moTa = el.Element("MoTa")?.Value.Trim();

                var matchedCat = categories.FirstOrDefault(c =>
                    string.Equals(c.Name, danhMuc, StringComparison.OrdinalIgnoreCase));

                newFoods.Add(new Food
                {
                    CategoryId = matchedCat?.Id ?? defaultCategoryId,
                    Name = tenMon,
                    Price = giaBan,
                    Calories = calories,
                    Protein = protein,
                    Carbs = carbs,
                    Fat = fat,
                    Description = string.IsNullOrWhiteSpace(moTa) ? "Món ăn dinh dưỡng nhập từ XML" : moTa,
                    ImageUrl = DefaultFoodImageUrl,
                    Ingredients = "Nguyên liệu tươi sạch, chuẩn EatClean",
                    Allergens = "Không có",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                });
            }

            _context.Foods.AddRange(newFoods);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Kiểm định XSD thành công! Đã nhập {newFoods.Count} món ăn vào cơ sở dữ liệu.",
                importedCount = newFoods.Count,
                importedFoods = newFoods.Select(f => new
                {
                    f.Id,
                    f.Name,
                    f.CategoryId,
                    f.Price,
                    f.Calories,
                    f.Protein,
                    f.Carbs,
                    f.Fat
                })
            });
        }

        /// <summary>
        /// Endpoint 4a: Tải về file XML mẫu hợp lệ 100% theo chuẩn thucdon.xsd.
        /// </summary>
        [HttpGet("sample-valid")]
        public IActionResult DownloadSampleValid()
        {
            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("ThucDonNutriBite",
                    new XAttribute("NgayXuat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                    new XElement("MonAn",
                        new XElement("MaMon", 0),
                        new XElement("TenMon", "Cơm Gạo Lứt Ức Gà Sốt Tiêu Đen (XML)"),
                        new XElement("DanhMuc", "Tăng cơ"),
                        new XElement("GiaBan", 68000),
                        new XElement("Calories", 460),
                        new XElement("Protein", 38.5),
                        new XElement("Carbs", 48),
                        new XElement("Fat", 9.5),
                        new XElement("MoTa", "Món ăn EatClean giàu đạm, ít béo, phù hợp người tập luyện.")
                    ),
                    new XElement("MonAn",
                        new XElement("MaMon", 0),
                        new XElement("TenMon", "Salad Cá Hồi Bơ Hạt Chia (XML)"),
                        new XElement("DanhMuc", "Giảm cân"),
                        new XElement("GiaBan", 92000),
                        new XElement("Calories", 340),
                        new XElement("Protein", 26),
                        new XElement("Carbs", 14),
                        new XElement("Fat", 19),
                        new XElement("MoTa", "Cá hồi Na Uy áp chảo kèm rau xanh hữu cơ và sốt mè rang.")
                    )
                )
            );

            var xmlBytes = SerializeXDocument(doc);
            return File(xmlBytes, "application/xml", "thucdon_mau_hop_le.xml");
        }

        /// <summary>
        /// Endpoint 4b: Tải về file XML mẫu cố tình vi phạm XSD để test/demo Validation.
        /// </summary>
        [HttpGet("sample-invalid")]
        public IActionResult DownloadSampleInvalid()
        {
            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("ThucDonNutriBite",
                    new XElement("MonAn",
                        // Cố tình thiếu thẻ <TenMon>
                        new XElement("DanhMuc", "DanhMucKhongTonTai"),
                        new XElement("GiaBan", -50000),
                        new XElement("Calories", 9500),
                        new XElement("Protein", -5),
                        new XElement("Carbs", 30),
                        new XElement("Fat", 10),
                        new XElement("MoTa", "File mẫu cố tình sai cấu trúc và ràng buộc XSD.")
                    )
                )
            );

            var xmlBytes = SerializeXDocument(doc);
            return File(xmlBytes, "application/xml", "thucdon_mau_loi.xml");
        }

        // ==================== PHẦN 2: XSLT RENDER & XPATH QUERY ====================

        /// <summary>
        /// Phần 2 - Endpoint 1: Biến đổi trực tiếp hóa đơn XML bằng hoadon.xslt thành HTML5 sẵn sàng in.
        /// </summary>
        [HttpGet("render-invoice/{orderId:int}")]
        public async Task<IActionResult> RenderInvoice(int orderId)
        {
            var doc = await BuildOrderXDocumentAsync(orderId);
            if (doc == null)
            {
                return NotFound(new { message = $"Không tìm thấy đơn hàng #{orderId} để xuất hóa đơn." });
            }

            var htmlOutput = TransformWithXslt(doc, "hoadon.xslt");
            return Content(htmlOutput, "text/html; charset=utf-8");
        }

        /// <summary>
        /// Phần 2 - Endpoint 2: Biến đổi thông tin 1 món ăn bằng tem_dinh_duong.xslt thành Tem nhãn dinh dưỡng.
        /// </summary>
        [HttpGet("render-nutrition-label/{foodId:int}")]
        public async Task<IActionResult> RenderNutritionLabel(int foodId)
        {
            var food = await _context.Foods
                .Include(f => f.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == foodId);

            if (food == null)
            {
                return NotFound(new { message = $"Không tìm thấy món ăn #{foodId} để tạo tem dinh dưỡng." });
            }

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                BuildFoodElement(food)
            );

            var htmlOutput = TransformWithXslt(doc, "tem_dinh_duong.xslt");
            return Content(htmlOutput, "text/html; charset=utf-8");
        }

        private static readonly Dictionary<string, string> XPathPresets = new(StringComparer.OrdinalIgnoreCase)
        {
            ["all"] = "//MonAn",
            ["eatclean"] = "//MonAn[Calories <= 450]",
            ["high-protein"] = "//MonAn[Protein >= 25]",
            ["budget"] = "//MonAn[GiaBan <= 55000]",
            ["low-fat"] = "//MonAn[Fat <= 10]"
        };

        /// <summary>
        /// Phần 2 - Endpoint 3: Truy vấn & thống kê thực đơn bằng XPath (hỗ trợ cả Preset và biểu thức tùy ý).
        /// </summary>
        [HttpGet("xpath-query")]
        public async Task<IActionResult> XPathQuery([FromQuery] string? expr, [FromQuery] string? preset)
        {
            string executedXPath;
            if (!string.IsNullOrWhiteSpace(expr))
            {
                executedXPath = expr.Trim();
            }
            else if (!string.IsNullOrWhiteSpace(preset))
            {
                if (!XPathPresets.TryGetValue(preset.Trim(), out var mapped))
                {
                    return BadRequest(new
                    {
                        message = $"Preset '{preset}' không hợp lệ. Các preset hỗ trợ: {string.Join(", ", XPathPresets.Keys)}."
                    });
                }
                executedXPath = mapped;
            }
            else
            {
                executedXPath = "//MonAn";
            }

            var latestPath = await EnsureLatestMenuXmlAsync();
            var xpathDoc = new XPathDocument(latestPath);
            var navigator = xpathDoc.CreateNavigator();

            object evalResult;
            try
            {
                evalResult = navigator.Evaluate(executedXPath);
            }
            catch (XPathException ex)
            {
                return BadRequest(new
                {
                    message = $"Lỗi cú pháp XPath: {ex.Message}",
                    executedXPath
                });
            }

            if (evalResult is XPathNodeIterator iterator)
            {
                var items = new List<object>();
                while (iterator.MoveNext())
                {
                    var node = iterator.Current;
                    if (node == null) continue;

                    if (node.Name == "MonAn")
                    {
                        items.Add(new
                        {
                            maMon = ParseInt(node.SelectSingleNode("MaMon")?.Value),
                            tenMon = node.SelectSingleNode("TenMon")?.Value ?? string.Empty,
                            danhMuc = node.SelectSingleNode("DanhMuc")?.Value ?? string.Empty,
                            giaBan = ParseDecimal(node.SelectSingleNode("GiaBan")?.Value),
                            calories = ParseInt(node.SelectSingleNode("Calories")?.Value),
                            protein = ParseDouble(node.SelectSingleNode("Protein")?.Value),
                            carbs = ParseDouble(node.SelectSingleNode("Carbs")?.Value),
                            fat = ParseDouble(node.SelectSingleNode("Fat")?.Value),
                            moTa = node.SelectSingleNode("MoTa")?.Value ?? string.Empty,
                            rawXml = node.OuterXml
                        });
                    }
                    else
                    {
                        items.Add(new
                        {
                            nodeName = node.Name,
                            value = node.Value,
                            rawXml = node.OuterXml
                        });
                    }
                }

                return Ok(new
                {
                    executedXPath,
                    resultType = "nodes",
                    scalarValue = (object?)null,
                    totalMatched = items.Count,
                    items
                });
            }

            return Ok(new
            {
                executedXPath,
                resultType = "scalar",
                scalarValue = evalResult,
                totalMatched = 0,
                items = Array.Empty<object>()
            });
        }

        private static int ParseInt(string? val) =>
            int.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out var r) ? r : 0;

        private static decimal ParseDecimal(string? val) =>
            decimal.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out var r) ? r : 0m;

        private static double ParseDouble(string? val) =>
            double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out var r) ? r : 0d;
    }
}
