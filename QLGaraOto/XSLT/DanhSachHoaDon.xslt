<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:output method="html" encoding="utf-8" indent="yes"/>

	<xsl:template match="/">
		<html>
			<head>
				<meta charset="utf-8"/>
				<title>Danh sách hóa đơn gara ô tô</title>
				<style>
					body {
					font-family: Arial;
					margin: 30px;
					background-color: #f4f6f9;
					}
					h2 {
					text-align: center;
					color: #1e3a5f;
					}
					table {
					width: 100%;
					border-collapse: collapse;
					background: white;
					}
					th, td {
					border: 1px solid #d5dce5;
					padding: 10px;
					text-align: center;
					}
					th {
					background-color: #1e3a5f;
					color: white;
					}
					tr:nth-child(even) {
					background-color: #eef3f8;
					}
				</style>
			</head>

			<body>
				<h2>DANH SÁCH HÓA ĐƠN GARA Ô TÔ</h2>

				<table>
					<tr>
						<th>Mã hóa đơn</th>
						<th>Mã phiếu</th>
						<th>Mã nhân viên</th>
						<th>Ngày lập</th>
						<th>Tổng tiền</th>
						<th>Đã thanh toán</th>
						<th>Còn phải trả</th>
						<th>Trạng thái thanh toán</th>
					</tr>

					<xsl:for-each select="DanhSachHoaDon/HoaDon">
						<tr>
							<td>
								<xsl:value-of select="@MaHD"/>
							</td>
							<td>
								<xsl:value-of select="MaPhieu"/>
							</td>
							<td>
								<xsl:value-of select="MaNVLap"/>
							</td>
							<td>
								<xsl:value-of select="NgayLap"/>
							</td>
							<td>
								<xsl:value-of select="TongTien"/>
							</td>
							<td>
								<xsl:value-of select="DaThanhToan"/>
							</td>
							<td>
								<xsl:value-of select="number(TongTien) - number(DaThanhToan)"/>
							</td>
							<td>
								<xsl:value-of select="TrangThaiThanhToan"/>
							</td>
						</tr>
					</xsl:for-each>
				</table>
			</body>
		</html>
	</xsl:template>

</xsl:stylesheet>
