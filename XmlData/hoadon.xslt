<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" doctype-system="about:legacy-compat" />

  <xsl:template match="/HoaDonNutriBite">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>Hóa Đơn NutriBite #<xsl:value-of select="MaDonHang" /></title>
        <style>
          * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
          }
          body {
            font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
            background-color: #f3f4f6;
            color: #1f2937;
            padding: 24px;
            line-height: 1.5;
          }
          .invoice-container {
            max-width: 820px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 10px 25px rgba(0, 0, 0, 0.08);
            overflow: hidden;
            border: 1px solid #e5e7eb;
          }
          .invoice-header {
            background: linear-gradient(135deg, #10b981 0%, #059669 100%);
            color: #ffffff;
            padding: 28px 32px;
            display: flex;
            justify-content: space-between;
            align-items: center;
          }
          .brand h1 {
            font-size: 26px;
            font-weight: 800;
            letter-spacing: -0.5px;
          }
          .brand p {
            font-size: 13px;
            opacity: 0.9;
            margin-top: 2px;
          }
          .invoice-title {
            text-align: right;
          }
          .invoice-title h2 {
            font-size: 20px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 1px;
          }
          .invoice-title .order-code {
            font-size: 15px;
            font-weight: 600;
            background: rgba(255, 255, 255, 0.2);
            padding: 4px 12px;
            border-radius: 20px;
            display: inline-block;
            margin-top: 6px;
          }
          .invoice-body {
            padding: 28px 32px;
          }
          .info-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin-bottom: 26px;
            padding-bottom: 20px;
            border-bottom: 2px dashed #e5e7eb;
          }
          .info-box h3 {
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: 0.8px;
            color: #10b981;
            margin-bottom: 8px;
            font-weight: 700;
          }
          .info-box p {
            font-size: 14px;
            color: #374151;
            margin-bottom: 4px;
          }
          .info-box strong {
            color: #111827;
          }
          table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 24px;
          }
          thead th {
            background-color: #ecfdf5;
            color: #065f46;
            font-size: 12px;
            font-weight: 700;
            text-transform: uppercase;
            padding: 12px 10px;
            text-align: left;
            border-bottom: 2px solid #10b981;
          }
          thead th.num,
          tbody td.num {
            text-align: right;
          }
          thead th.center,
          tbody td.center {
            text-align: center;
          }
          tbody td {
            padding: 12px 10px;
            font-size: 14px;
            border-bottom: 1px solid #f3f4f6;
          }
          tbody tr:hover {
            background-color: #f9fafb;
          }
          .summary-section {
            display: grid;
            grid-template-columns: 1.2fr 1fr;
            gap: 24px;
            align-items: start;
          }
          .nutrition-card {
            background: #f0fdf4;
            border: 1px solid #bbf7d0;
            border-radius: 10px;
            padding: 16px;
          }
          .nutrition-card h4 {
            font-size: 13px;
            font-weight: 700;
            color: #065f46;
            text-transform: uppercase;
            margin-bottom: 12px;
          }
          .macro-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 8px;
            text-align: center;
          }
          .macro-item {
            background: #ffffff;
            border-radius: 8px;
            padding: 8px 4px;
            border: 1px solid #d1fae5;
          }
          .macro-item .val {
            font-size: 15px;
            font-weight: 800;
            color: #059669;
          }
          .macro-item .lbl {
            font-size: 11px;
            color: #6b7280;
            margin-top: 2px;
          }
          .total-card {
            background: #f9fafb;
            border: 1px solid #e5e7eb;
            border-radius: 10px;
            padding: 16px 20px;
          }
          .total-row {
            display: flex;
            justify-content: space-between;
            font-size: 14px;
            margin-bottom: 8px;
            color: #4b5563;
          }
          .total-row.grand {
            margin-top: 12px;
            padding-top: 12px;
            border-top: 2px solid #10b981;
            font-size: 18px;
            font-weight: 800;
            color: #059669;
            margin-bottom: 0;
          }
          .invoice-footer {
            margin-top: 28px;
            padding-top: 16px;
            border-top: 1px solid #e5e7eb;
            display: flex;
            justify-content: space-between;
            align-items: center;
            font-size: 13px;
            color: #6b7280;
          }
          .btn-print {
            background-color: #10b981;
            color: #ffffff;
            border: none;
            padding: 10px 20px;
            font-size: 14px;
            font-weight: 600;
            border-radius: 8px;
            cursor: pointer;
            transition: background-color 0.2s;
          }
          .btn-print:hover {
            background-color: #059669;
          }
          @media print {
            body {
              background: #ffffff;
              padding: 0;
            }
            .invoice-container {
              box-shadow: none;
              border: none;
              max-width: 100%;
            }
            .no-print {
              display: none !important;
            }
          }
        </style>
      </head>
      <body>
        <div class="invoice-container">
          <div class="invoice-header">
            <div class="brand">
              <h1>NutriBite EatClean</h1>
              <p>Thực phẩm dinh dưỡng chuẩn khoa học • Sống khỏe mỗi ngày</p>
            </div>
            <div class="invoice-title">
              <h2>Hóa Đơn Thanh Toán</h2>
              <div class="order-code">Mã đơn: #<xsl:value-of select="MaDonHang" /></div>
            </div>
          </div>

          <div class="invoice-body">
            <div class="info-grid">
              <div class="info-box">
                <h3>Thông Tin Khách Hàng</h3>
                <p><strong>Khách hàng:</strong> <xsl:value-of select="KhachHang/HoTen" /></p>
                <p><strong>Số điện thoại:</strong> <xsl:value-of select="KhachHang/SoDienThoai" /></p>
                <p><strong>Email:</strong> <xsl:value-of select="KhachHang/Email" /></p>
                <p><strong>Địa chỉ giao:</strong> <xsl:value-of select="KhachHang/DiaChiGiao" /></p>
              </div>
              <div class="info-box">
                <h3>Thông Tin Đơn Hàng</h3>
                <p><strong>Ngày đặt:</strong> <xsl:value-of select="NgayDat" /></p>
                <p><strong>Hình thức:</strong> <xsl:value-of select="LoaiDon" /></p>
                <p><strong>Trạng thái đơn:</strong> <xsl:value-of select="TrangThaiDon" /></p>
                <p><strong>Thanh toán:</strong> <xsl:value-of select="TrangThaiThanhToan" /></p>
              </div>
            </div>

            <table>
              <thead>
                <tr>
                  <th style="width: 40%;">Tên món</th>
                  <th class="center" style="width: 12%;">SL</th>
                  <th class="num" style="width: 16%;">Đơn giá</th>
                  <th class="num" style="width: 18%;">Thành tiền</th>
                  <th class="num" style="width: 14%;">Calo</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="ChiTietMonAn/MonAn">
                  <tr>
                    <td><strong><xsl:value-of select="TenMon" /></strong></td>
                    <td class="center"><xsl:value-of select="SoLuong" /></td>
                    <td class="num"><xsl:value-of select="format-number(DonGia, '#,##0')" /> đ</td>
                    <td class="num"><strong><xsl:value-of select="format-number(ThanhTien, '#,##0')" /> đ</strong></td>
                    <td class="num"><xsl:value-of select="TongCalories" /> kcal</td>
                  </tr>
                </xsl:for-each>
              </tbody>
            </table>

            <div class="summary-section">
              <div class="nutrition-card">
                <h4>Tổng Dinh Dưỡng Đơn Hàng</h4>
                <div class="macro-grid">
                  <div class="macro-item">
                    <div class="val"><xsl:value-of select="TongDinhDuong/Calories" /></div>
                    <div class="lbl">Calories (kcal)</div>
                  </div>
                  <div class="macro-item">
                    <div class="val"><xsl:value-of select="TongDinhDuong/Protein" />g</div>
                    <div class="lbl">Protein</div>
                  </div>
                  <div class="macro-item">
                    <div class="val"><xsl:value-of select="TongDinhDuong/Carbs" />g</div>
                    <div class="lbl">Carbs</div>
                  </div>
                  <div class="macro-item">
                    <div class="val"><xsl:value-of select="TongDinhDuong/Fat" />g</div>
                    <div class="lbl">Fat</div>
                  </div>
                </div>
              </div>

              <div class="total-card">
                <div class="total-row">
                  <span>Ghi chú đơn:</span>
                  <span>
                    <xsl:choose>
                      <xsl:when test="string-length(normalize-space(GhiChu)) &gt; 0">
                        <xsl:value-of select="GhiChu" />
                      </xsl:when>
                      <xsl:otherwise>Không có</xsl:otherwise>
                    </xsl:choose>
                  </span>
                </div>
                <div class="total-row grand">
                  <span>Tổng thanh toán:</span>
                  <span><xsl:value-of select="format-number(TongTien, '#,##0')" /> VNĐ</span>
                </div>
              </div>
            </div>

            <div class="invoice-footer">
              <span>Cảm ơn bạn đã tin chọn NutriBite EatClean!</span>
              <button type="button" class="btn-print no-print" onclick="window.print()">In hóa đơn</button>
            </div>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
