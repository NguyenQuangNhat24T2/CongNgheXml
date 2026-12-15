<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" doctype-system="about:legacy-compat" />

  <xsl:template match="/MonAn">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>Tem Dinh Dưỡng - <xsl:value-of select="TenMon" /></title>
        <style>
          * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
          }
          body {
            font-family: 'Helvetica Neue', Helvetica, Arial, sans-serif;
            background-color: #f3f4f6;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            min-height: 100vh;
            padding: 24px;
            color: #000000;
          }
          .label-wrapper {
            background: #ffffff;
            width: 340px;
            border: 3px solid #000000;
            padding: 12px 14px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.12);
          }
          .brand-bar {
            display: flex;
            justify-content: space-between;
            align-items: baseline;
            border-bottom: 1px solid #000000;
            padding-bottom: 4px;
            margin-bottom: 6px;
            font-size: 11px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
          }
          .dish-name {
            font-size: 18px;
            font-weight: 900;
            line-height: 1.2;
            margin-bottom: 4px;
          }
          .dish-meta {
            display: flex;
            justify-content: space-between;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 8px;
          }
          .facts-title {
            font-size: 28px;
            font-weight: 900;
            letter-spacing: -0.5px;
            border-top: 8px solid #000000;
            border-bottom: 1px solid #000000;
            padding: 4px 0;
          }
          .serving-row {
            font-size: 13px;
            padding: 4px 0;
            border-bottom: 6px solid #000000;
            display: flex;
            justify-content: space-between;
            font-weight: 700;
          }
          .calories-row {
            display: flex;
            justify-content: space-between;
            align-items: flex-end;
            padding: 6px 0;
            border-bottom: 5px solid #000000;
          }
          .calories-left .small {
            font-size: 11px;
            font-weight: 700;
            display: block;
          }
          .calories-left .big {
            font-size: 22px;
            font-weight: 900;
          }
          .calories-val {
            font-size: 38px;
            font-weight: 900;
            line-height: 1;
          }
          .dv-header {
            text-align: right;
            font-size: 11px;
            font-weight: 700;
            padding: 4px 0;
            border-bottom: 1px solid #000000;
          }
          .nutrient-row {
            display: flex;
            justify-content: space-between;
            font-size: 14px;
            padding: 6px 0;
            border-bottom: 1px solid #000000;
          }
          .nutrient-row.thick {
            border-bottom: 5px solid #000000;
          }
          .nutrient-name strong {
            font-weight: 900;
          }
          .nutrient-dv {
            font-weight: 800;
          }
          .footnote {
            font-size: 10px;
            line-height: 1.35;
            padding-top: 8px;
            color: #111111;
          }
          .actions {
            margin-top: 18px;
            text-align: center;
          }
          .btn-print {
            background-color: #000000;
            color: #ffffff;
            border: none;
            padding: 10px 22px;
            font-size: 14px;
            font-weight: 700;
            border-radius: 6px;
            cursor: pointer;
          }
          .btn-print:hover {
            background-color: #222222;
          }
          @media print {
            body {
              background: #ffffff;
              padding: 0;
              min-height: auto;
            }
            .label-wrapper {
              box-shadow: none;
            }
            .no-print {
              display: none !important;
            }
          }
        </style>
      </head>
      <body>
        <div class="label-wrapper">
          <div class="brand-bar">
            <span>NutriBite EatClean</span>
            <span><xsl:value-of select="DanhMuc" /></span>
          </div>
          <div class="dish-name"><xsl:value-of select="TenMon" /></div>
          <div class="dish-meta">
            <span>Mã món: #<xsl:value-of select="MaMon" /></span>
            <span>Giá: <xsl:value-of select="format-number(GiaBan, '#,##0')" /> VNĐ</span>
          </div>

          <div class="facts-title">Nutrition Facts</div>
          <div class="serving-row">
            <span>Khẩu phần</span>
            <span>1 Hộp tiêu chuẩn</span>
          </div>

          <div class="calories-row">
            <div class="calories-left">
              <span class="small">Năng lượng</span>
              <span class="big">Calories</span>
            </div>
            <div class="calories-val"><xsl:value-of select="Calories" /></div>
          </div>

          <div class="dv-header">% Giá trị hằng ngày*</div>

          <!-- Protein: chuẩn 50g/ngày -->
          <div class="nutrient-row">
            <div class="nutrient-name">
              <strong>Protein</strong>&#160;<xsl:value-of select="Protein" />g
            </div>
            <div class="nutrient-dv">
              <xsl:value-of select="round((Protein div 50) * 100)" />%
            </div>
          </div>

          <!-- Carbs: chuẩn 275g/ngày -->
          <div class="nutrient-row">
            <div class="nutrient-name">
              <strong>Carbohydrate</strong>&#160;<xsl:value-of select="Carbs" />g
            </div>
            <div class="nutrient-dv">
              <xsl:value-of select="round((Carbs div 275) * 100)" />%
            </div>
          </div>

          <!-- Fat: chuẩn 78g/ngày -->
          <div class="nutrient-row thick">
            <div class="nutrient-name">
              <strong>Chất béo (Fat)</strong>&#160;<xsl:value-of select="Fat" />g
            </div>
            <div class="nutrient-dv">
              <xsl:value-of select="round((Fat div 78) * 100)" />%
            </div>
          </div>

          <div class="footnote">
            * Phần trăm Giá trị hằng ngày (% Daily Value) được tính dựa trên chế độ ăn 2.000 kcal/ngày (Protein 50g, Carbs 275g, Fat 78g).
          </div>
        </div>

        <div class="actions no-print">
          <button type="button" class="btn-print" onclick="window.print()">In tem nhãn</button>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
