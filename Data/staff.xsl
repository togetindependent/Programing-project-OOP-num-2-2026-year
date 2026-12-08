<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />

  <!-- Корінь документа: заголовок і таблиця -->
  <xsl:template match="/staff">
    <html>
      <head>
        <title>Кадри: освіта працівників</title>
        <style>
          body { font-family: Segoe UI, Arial, sans-serif; margin: 24px; }
          table { border-collapse: collapse; width: 100%; }
          th, td { border: 1px solid #888; padding: 6px 10px; vertical-align: top; text-align: left; }
          th { background: #e8e4f8; }
          .edu { margin: 0 0 6px 0; }
          .level { font-weight: bold; }
        </style>
      </head>
      <body>
        <h2>Кадри: освіта працівників</h2>
        <p>Кількість працівників: <xsl:value-of select="count(employee)" /></p>
        <table>
          <tr>
            <th>№</th>
            <th>П.І.П.</th>
            <th>Факультет</th>
            <th>Кафедра</th>
            <th>Посада, науковий ступінь</th>
            <th>Освіта</th>
          </tr>
          <xsl:apply-templates select="employee">
            <xsl:sort select="@fullName" />
          </xsl:apply-templates>
        </table>
      </body>
    </html>
  </xsl:template>

  <!-- Один працівник = один рядок таблиці -->
  <xsl:template match="employee">
    <tr>
      <td><xsl:value-of select="position()" /></td>
      <td><b><xsl:value-of select="@fullName" /></b></td>
      <td><xsl:value-of select="@faculty" /></td>
      <td><xsl:value-of select="@department" /></td>
      <td>
        <xsl:value-of select="@position" />
        <xsl:if test="@degree">
          <br /><i><xsl:value-of select="@degree" /></i>
        </xsl:if>
      </td>
      <td>
        <xsl:for-each select="education">
          <xsl:sort select="@startDate" />
          <p class="edu">
            <span class="level"><xsl:value-of select="@level" /></span>:
            <xsl:value-of select="@institution" />,
            <xsl:value-of select="@specialty" />
            (<xsl:value-of select="@startDate" />
            <xsl:choose>
              <xsl:when test="@endDate"> – <xsl:value-of select="@endDate" /></xsl:when>
              <xsl:otherwise> – <xsl:value-of select="@status" /></xsl:otherwise>
            </xsl:choose>)
          </p>
        </xsl:for-each>
      </td>
    </tr>
  </xsl:template>
</xsl:stylesheet>
