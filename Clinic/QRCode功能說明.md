# QR Code 產生器 - 安裝與使用說明

## 功能說明
此功能可以將 URL 連結轉換成 QR Code 圖檔，支援多種圖片格式（PNG、JPG、BMP、GIF）。

## 已建立的檔案
1. **Clinic\Common\QRCodeGenerator.vb** - QR Code 產生器類別
2. **Clinic\輔助工具及表單\Forms\frmQRCodeGenerator.vb** - QR Code 產生器表單
3. **Clinic\輔助工具及表單\Forms\frmQRCodeGenerator.Designer.vb** - 表單設計檔

## 安裝步驟

### 步驟 1: 關閉方案
請先在 Visual Studio 中關閉目前的方案。

### 步驟 2: 手動新增 QRCoder NuGet 套件參考

#### 方法一：使用 Visual Studio NuGet 套件管理員（建議）
1. 重新開啟方案
2. 在「方案總管」中，對 **Clinic (Enherya)** 專案按右鍵
3. 選擇「管理 NuGet 套件」
4. 搜尋 **QRCoder**
5. 安裝版本 **1.6.0** 或更新版本
6. 等待安裝完成

#### 方法二：手動編輯專案檔（如果方法一失敗）
1. 關閉 Visual Studio
2. 使用文字編輯器開啟 `Clinic\Enherya.vbproj`
3. 找到這一行：
   ```xml
   <Reference Include="Syncfusion.Shared.Base, Version=26.2462.14.0, Culture=neutral, PublicKeyToken=3d67ed1f87d44c89, processorArchitecture=MSIL">
     <HintPath>..\packages\Syncfusion.Shared.Base.26.2.14\lib\net462\Syncfusion.Shared.Base.dll</HintPath>
   </Reference>
   ```

4. 在它後面新增以下內容：
   ```xml
   <Reference Include="QRCoder, Version=1.6.0.0, Culture=neutral, PublicKeyToken=c4ed5b9ae8358a28, processorArchitecture=MSIL">
     <HintPath>..\packages\QRCoder.1.6.0\lib\net40\QRCoder.dll</HintPath>
   </Reference>
   ```

5. 儲存檔案
6. 在專案根目錄執行以下指令：
   ```powershell
   dotnet restore Beauty2017.sln
   ```
7. 重新開啟 Visual Studio

### 步驟 3: 將新檔案加入專案
如果新建立的檔案沒有自動加入專案，請手動加入：
1. 在「方案總管」中，對 **Clinic (Enherya)** 專案展開
2. 找到 **Common** 資料夾，確認 **QRCodeGenerator.vb** 已加入
3. 找到 **輔助工具及表單\Forms** 資料夾，確認 **frmQRCodeGenerator.vb** 和 **frmQRCodeGenerator.Designer.vb** 已加入
4. 如果沒有看到這些檔案：
   - 對相應資料夾按右鍵 → 加入 → 現有項目
   - 選擇對應的 .vb 檔案

### 步驟 4: 建置專案
1. 在「建置」選單中選擇「重建方案」
2. 確認沒有編譯錯誤

## 使用方法

### 方法一：直接開啟表單
```vb
Dim frm As New frmQRCodeGenerator()
frm.ShowDialog()
```

### 方法二：在程式碼中直接使用 QRCodeGenerator 類別

#### 生成 QR Code 圖片：
```vb
' 生成 QR Code 並顯示在 PictureBox
Dim url As String = "https://www.example.com"
Dim qrImage As Bitmap = QRCodeGenerator.GenerateQRCode(url)
PictureBox1.Image = qrImage
```

#### 儲存 QR Code 為圖檔：
```vb
' 儲存為 PNG 檔案
Dim url As String = "https://www.example.com"
Dim filePath As String = "C:\Temp\QRCode.png"
QRCodeGenerator.SaveQRCodeToFile(url, filePath)

' 儲存為 JPG 檔案
QRCodeGenerator.SaveQRCodeToFile(url, "C:\Temp\QRCode.jpg", 20, ImageFormat.Jpeg)
```

#### 驗證 URL：
```vb
Dim url As String = "https://www.example.com"
If QRCodeGenerator.IsValidUrl(url) Then
    ' URL 格式正確
    Dim qrImage As Bitmap = QRCodeGenerator.GenerateQRCode(url)
Else
    MessageBox.Show("URL 格式不正確")
End If
```

## 表單功能說明

### frmQRCodeGenerator 表單提供以下功能：
1. **URL 輸入** - 輸入要轉換的網址
2. **像素大小設定** - 調整 QR Code 的大小（5-50）
3. **生成 QR Code** - 按鈕生成並預覽 QR Code
4. **圖片格式選擇** - 支援 PNG、JPG、BMP、GIF
5. **儲存圖檔** - 將 QR Code 儲存為圖檔
6. **複製到剪貼簿** - 快速複製 QR Code 圖片
7. **清除** - 清除所有輸入和預覽
8. **狀態顯示** - 顯示目前操作狀態

## 參數說明

### QRCodeGenerator.GenerateQRCode()
- **url** (String): 要轉換的 URL
- **pixelPerModule** (Integer, 選用): 每個模組的像素大小，預設為 20

### QRCodeGenerator.SaveQRCodeToFile()
- **url** (String): 要轉換的 URL
- **filePath** (String): 儲存路徑
- **pixelPerModule** (Integer, 選用): 每個模組的像素大小，預設為 20
- **imageFormat** (ImageFormat, 選用): 圖片格式，預設為 PNG

## 注意事項
1. 確保 URL 格式正確（以 http:// 或 https:// 開頭）
2. QR Code 的大小會影響掃描距離，建議使用 15-25 的像素大小
3. 儲存圖檔時，請確保有足夠的磁碟空間和寫入權限
4. 如果 URL 包含中文或特殊字元，請確保使用 UTF-8 編碼

## 錯誤處理
所有方法都包含完整的錯誤處理，如果發生錯誤會拋出有意義的例外訊息。

## 範例：整合到現有功能
如果要在現有的表單中加入 QR Code 功能，可以：

```vb
' 在按鈕點擊事件中
Private Sub btnGenerateQR_Click(sender As Object, e As EventArgs) Handles btnGenerateQR.Click
    Try
        ' 假設您有一個 URL 字串
        Dim url As String = txtCustomerLink.Text

        ' 生成 QR Code
        Dim qrImage As Bitmap = QRCodeGenerator.GenerateQRCode(url, 20)

        ' 顯示在 PictureBox
        picQRCode.Image = qrImage
        picQRCode.SizeMode = PictureBoxSizeMode.Zoom

        MessageBox.Show("QR Code 生成成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information)

    Catch ex As Exception
        MessageBox.Show($"生成 QR Code 時發生錯誤：{vbCrLf}{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
End Sub
```

## 技術細節
- **使用的 NuGet 套件**: QRCoder 1.6.0
- **錯誤修正等級**: Q (25% 的資料可被修復)
- **支援的 .NET Framework**: 4.8
- **相依性**: System.Drawing, System.Drawing.Imaging

## 疑難排解

### 問題：找不到 QRCoder 命名空間
**解決方法**: 確認 QRCoder NuGet 套件已正確安裝，並重建專案。

### 問題：生成的 QR Code 太小或太大
**解決方法**: 調整 `pixelPerModule` 參數，建議值為 15-25。

### 問題：無法儲存圖檔
**解決方法**: 
1. 檢查檔案路徑是否正確
2. 確認有寫入權限
3. 確認磁碟空間充足

## 更新記錄
- 2025-01-XX: 初始版本
  - 實作基本 QR Code 生成功能
  - 建立使用者介面表單
  - 支援多種圖片格式
  - 加入 URL 驗證功能

## 聯絡資訊
如有任何問題或建議，請聯絡開發團隊。
