<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:output method="html" encoding="utf-8" indent="yes"/>

	<xsl:template match="/">
		<html>
			<head>
				<meta charset="utf-8"/>
				<title>Danh sách phiếu tiếp nhận</title>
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
				<h2>DANH SÁCH PHIẾU TIẾP NHẬN GARA Ô TÔ</h2>

				<table>
					<tr>
						<th>Mã phiếu</th>
						<th>Biển số xe</th>
						<th>Nhân viên tiếp nhận</th>
						<th>Thợ kỹ thuật</th>
						<th>Ngày tiếp nhận</th>
						<th>Số km</th>
						<th>Yêu cầu khách hàng</th>
						<th>Trạng thái xử lý</th>
					</tr>

					<xsl:for-each select="DanhSachPhieu/PhieuTiepNhan">
						<tr>
							<td>
								<xsl:value-of select="@MaPhieu"/>
							</td>
							<td>
								<xsl:value-of select="BienSo"/>
							</td>
							<td>
								<xsl:value-of select="MaNVTiepNhan"/>
							</td>
							<td>
								<xsl:value-of select="MaTho"/>
							</td>
							<td>
								<xsl:value-of select="NgayTiepNhan"/>
							</td>
							<td>
								<xsl:value-of select="SoKm"/>
							</td>
							<td>
								<xsl:value-of select="YeuCauKhachHang"/>
							</td>
							<td>
								<xsl:value-of select="TrangThaiXuLy"/>
							</td>
						</tr>
					</xsl:for-each>
				</table>
			</body>
		</html>
	</xsl:template>

</xsl:stylesheet>
