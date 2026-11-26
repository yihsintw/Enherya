<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc護理師跟診統計
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim UltraDataBand1 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ByHour")
        Dim UltraDataBand2 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("list0")
        Dim UltraDataBand3 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail0")
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("space")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_period")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hour")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hour")
        Dim UltraDataColumn13 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataBand4 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("detail")
        Dim UltraDataBand5 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("list")
        Dim UltraDataColumn14 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("space")
        Dim UltraDataColumn15 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn16 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn17 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn18 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn19 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn20 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("detail_name")
        Dim UltraDataColumn21 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_period")
        Dim UltraDataColumn22 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hour")
        Dim UltraDataColumn23 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataBand6 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("ByCount")
        Dim UltraDataBand7 As Infragistics.Win.UltraWinDataSource.UltraDataBand = New Infragistics.Win.UltraWinDataSource.UltraDataBand("list1")
        Dim UltraDataColumn24 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("execute_date")
        Dim UltraDataColumn25 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("cust_name")
        Dim UltraDataColumn26 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("doctor_name")
        Dim UltraDataColumn27 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("order_num")
        Dim UltraDataColumn28 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_name")
        Dim UltraDataColumn29 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit")
        Dim UltraDataColumn30 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn31 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn32 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn33 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn34 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn35 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("bonus")
        Dim UltraDataColumn36 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim UltraDataColumn37 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("emp_name")
        Dim UltraDataColumn38 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("service_hour")
        Dim UltraDataColumn39 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("is_reviewed")
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("cashList", -1)
        Dim UltraGridColumn50 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn51 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hour")
        Dim Appearance49 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance50 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn52 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance51 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn53 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ByHour")
        Dim UltraGridColumn54 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail")
        Dim UltraGridColumn55 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("ByCount")
        Dim Appearance52 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance53 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand2 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ByHour", 0)
        Dim UltraGridColumn56 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn57 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hour")
        Dim Appearance54 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance55 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn58 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance56 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn59 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("list0")
        Dim Appearance57 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance58 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand3 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("list0", 1)
        Dim UltraGridColumn60 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn61 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn62 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim UltraGridColumn63 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn64 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn65 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_period")
        Dim UltraGridColumn66 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hour")
        Dim Appearance59 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance60 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn67 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim UltraGridColumn68 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail0")
        Dim Appearance61 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand4 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail0", 2)
        Dim UltraGridColumn69 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("space")
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn70 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance65 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand5 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("detail", 0)
        Dim UltraGridColumn71 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn72 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn73 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim UltraGridColumn74 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn75 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim UltraGridColumn76 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_period")
        Dim UltraGridColumn77 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_hour")
        Dim Appearance66 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance67 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn78 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance68 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn79 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("list")
        Dim Appearance69 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance70 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand6 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("list", 4)
        Dim UltraGridColumn80 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("space")
        Dim Appearance71 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn81 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("detail_name")
        Dim Appearance72 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance73 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand7 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("ByCount", 0)
        Dim UltraGridColumn82 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("emp_name")
        Dim UltraGridColumn83 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance74 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance75 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn84 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance76 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn85 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("list1")
        Dim Appearance77 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance78 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand8 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("list1", 6)
        Dim UltraGridColumn86 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("execute_date")
        Dim UltraGridColumn87 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("cust_name")
        Dim UltraGridColumn88 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("doctor_name")
        Dim UltraGridColumn89 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("order_num")
        Dim UltraGridColumn90 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("service_name")
        Dim UltraGridColumn91 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit")
        Dim UltraGridColumn92 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance79 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance80 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn93 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance81 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance82 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn94 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("bonus")
        Dim Appearance83 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance84 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn95 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("is_reviewed")
        Dim Appearance85 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance86 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.dsNurse = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.grdResult = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.bwLoad = New System.ComponentModel.BackgroundWorker()
        Me.lblTitle = New Infragistics.Win.Misc.UltraLabel()
        CType(Me.dsNurse, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dsNurse
        '
        UltraDataBand3.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2})
        UltraDataBand2.ChildBands.AddRange(New Object() {UltraDataBand3})
        UltraDataColumn3.DataType = GetType(Date)
        UltraDataColumn9.DataType = GetType(Double)
        UltraDataColumn10.DataType = GetType(Boolean)
        UltraDataBand2.Columns.AddRange(New Object() {UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10})
        UltraDataBand1.ChildBands.AddRange(New Object() {UltraDataBand2})
        UltraDataColumn12.DataType = GetType(Double)
        UltraDataColumn13.DataType = GetType(Boolean)
        UltraDataBand1.Columns.AddRange(New Object() {UltraDataColumn11, UltraDataColumn12, UltraDataColumn13})
        UltraDataBand5.Columns.AddRange(New Object() {UltraDataColumn14, UltraDataColumn15})
        UltraDataBand4.ChildBands.AddRange(New Object() {UltraDataBand5})
        UltraDataColumn16.DataType = GetType(Date)
        UltraDataColumn22.DataType = GetType(Double)
        UltraDataColumn23.DataType = GetType(Boolean)
        UltraDataBand4.Columns.AddRange(New Object() {UltraDataColumn16, UltraDataColumn17, UltraDataColumn18, UltraDataColumn19, UltraDataColumn20, UltraDataColumn21, UltraDataColumn22, UltraDataColumn23})
        UltraDataColumn24.DataType = GetType(Date)
        UltraDataColumn30.DataType = GetType(Integer)
        UltraDataColumn31.DataType = GetType(Integer)
        UltraDataColumn32.DataType = GetType(Integer)
        UltraDataColumn33.DataType = GetType(Boolean)
        UltraDataBand7.Columns.AddRange(New Object() {UltraDataColumn24, UltraDataColumn25, UltraDataColumn26, UltraDataColumn27, UltraDataColumn28, UltraDataColumn29, UltraDataColumn30, UltraDataColumn31, UltraDataColumn32, UltraDataColumn33})
        UltraDataBand6.ChildBands.AddRange(New Object() {UltraDataBand7})
        UltraDataColumn35.DataType = GetType(Integer)
        UltraDataColumn36.DataType = GetType(Boolean)
        UltraDataBand6.Columns.AddRange(New Object() {UltraDataColumn34, UltraDataColumn35, UltraDataColumn36})
        Me.dsNurse.Band.ChildBands.AddRange(New Object() {UltraDataBand1, UltraDataBand4, UltraDataBand6})
        UltraDataColumn38.DataType = GetType(Double)
        UltraDataColumn39.DataType = GetType(Boolean)
        Me.dsNurse.Band.Columns.AddRange(New Object() {UltraDataColumn37, UltraDataColumn38, UltraDataColumn39})
        Me.dsNurse.Band.Key = "cashList"
        '
        'grdResult
        '
        Me.grdResult.DataSource = Me.dsNurse
        Appearance8.BackColor = System.Drawing.Color.White
        Appearance8.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance8.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        Me.grdResult.DisplayLayout.Appearance = Appearance8
        UltraGridColumn50.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn50.Header.Caption = ""
        UltraGridColumn50.Header.VisiblePosition = 0
        UltraGridColumn50.Width = 303
        UltraGridColumn51.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance49.TextHAlignAsString = "Right"
        UltraGridColumn51.CellAppearance = Appearance49
        UltraGridColumn51.Format = "#,##0.#"
        Appearance50.TextHAlignAsString = "Right"
        UltraGridColumn51.Header.Appearance = Appearance50
        UltraGridColumn51.Header.Caption = "手術跟診時數"
        UltraGridColumn51.Header.VisiblePosition = 1
        UltraGridColumn51.Hidden = True
        UltraGridColumn51.Width = 117
        UltraGridColumn52.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance51.TextHAlignAsString = "Center"
        UltraGridColumn52.Header.Appearance = Appearance51
        UltraGridColumn52.Header.Caption = "己審核"
        UltraGridColumn52.Header.VisiblePosition = 2
        UltraGridColumn52.Hidden = True
        UltraGridColumn53.Header.VisiblePosition = 5
        UltraGridColumn54.Header.VisiblePosition = 3
        UltraGridColumn55.Header.VisiblePosition = 4
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn50, UltraGridColumn51, UltraGridColumn52, UltraGridColumn53, UltraGridColumn54, UltraGridColumn55})
        UltraGridBand1.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance52.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.CellAppearance = Appearance52
        UltraGridBand1.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        Appearance53.FontData.SizeInPoints = 11.0!
        UltraGridBand1.Override.HeaderAppearance = Appearance53
        UltraGridBand1.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[True]
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        UltraGridBand1.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.Bottom
        UltraGridBand1.SummaryFooterCaption = "獎金小計"
        UltraGridColumn56.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn56.Header.Caption = "護理師"
        UltraGridColumn56.Header.VisiblePosition = 0
        UltraGridColumn56.Width = 154
        UltraGridColumn57.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance54.TextHAlignAsString = "Right"
        UltraGridColumn57.CellAppearance = Appearance54
        Appearance55.TextHAlignAsString = "Right"
        UltraGridColumn57.Header.Appearance = Appearance55
        UltraGridColumn57.Header.Caption = "手術跟診時數"
        UltraGridColumn57.Header.VisiblePosition = 1
        UltraGridColumn57.Width = 118
        UltraGridColumn58.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance56.TextHAlignAsString = "Center"
        UltraGridColumn58.Header.Appearance = Appearance56
        UltraGridColumn58.Header.Caption = "己審核"
        UltraGridColumn58.Header.VisiblePosition = 2
        UltraGridColumn58.Width = 66
        UltraGridColumn59.Header.VisiblePosition = 3
        UltraGridBand2.Columns.AddRange(New Object() {UltraGridColumn56, UltraGridColumn57, UltraGridColumn58, UltraGridColumn59})
        UltraGridBand2.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance57.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.CellAppearance = Appearance57
        Appearance58.FontData.SizeInPoints = 11.0!
        UltraGridBand2.Override.HeaderAppearance = Appearance58
        UltraGridColumn60.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn60.Header.Caption = "日期"
        UltraGridColumn60.Header.VisiblePosition = 0
        UltraGridColumn60.Width = 132
        UltraGridColumn61.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn61.Header.Caption = "客戶"
        UltraGridColumn61.Header.VisiblePosition = 1
        UltraGridColumn62.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn62.Header.Caption = "醫師"
        UltraGridColumn62.Header.VisiblePosition = 2
        UltraGridColumn62.Width = 174
        UltraGridColumn63.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn63.Header.Caption = "訂單號碼"
        UltraGridColumn63.Header.VisiblePosition = 3
        UltraGridColumn63.Width = 107
        UltraGridColumn64.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn64.Header.Caption = "療程名稱"
        UltraGridColumn64.Header.VisiblePosition = 4
        UltraGridColumn64.Width = 284
        UltraGridColumn65.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn65.Header.Caption = "跟診起迄"
        UltraGridColumn65.Header.VisiblePosition = 5
        UltraGridColumn66.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance59.TextHAlignAsString = "Right"
        UltraGridColumn66.CellAppearance = Appearance59
        Appearance60.TextHAlignAsString = "Right"
        UltraGridColumn66.Header.Appearance = Appearance60
        UltraGridColumn66.Header.Caption = "跟診時數"
        UltraGridColumn66.Header.VisiblePosition = 6
        UltraGridColumn66.Width = 92
        UltraGridColumn67.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn67.Header.Caption = "己審核"
        UltraGridColumn67.Header.VisiblePosition = 7
        UltraGridColumn68.Header.VisiblePosition = 8
        UltraGridBand3.Columns.AddRange(New Object() {UltraGridColumn60, UltraGridColumn61, UltraGridColumn62, UltraGridColumn63, UltraGridColumn64, UltraGridColumn65, UltraGridColumn66, UltraGridColumn67, UltraGridColumn68})
        UltraGridBand3.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance61.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.CellAppearance = Appearance61
        Appearance62.FontData.SizeInPoints = 11.0!
        UltraGridBand3.Override.HeaderAppearance = Appearance62
        UltraGridColumn69.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance63.TextHAlignAsString = "Right"
        UltraGridColumn69.CellAppearance = Appearance63
        UltraGridColumn69.Header.Caption = ""
        UltraGridColumn69.Header.VisiblePosition = 0
        UltraGridColumn69.Width = 527
        UltraGridColumn70.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn70.Header.Caption = "療程名稱"
        UltraGridColumn70.Header.VisiblePosition = 1
        UltraGridColumn70.Width = 283
        UltraGridBand4.Columns.AddRange(New Object() {UltraGridColumn69, UltraGridColumn70})
        UltraGridBand4.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance64.FontData.SizeInPoints = 11.0!
        UltraGridBand4.Override.CellAppearance = Appearance64
        Appearance65.FontData.SizeInPoints = 11.0!
        UltraGridBand4.Override.HeaderAppearance = Appearance65
        UltraGridColumn71.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn71.Header.Caption = "日期"
        UltraGridColumn71.Header.VisiblePosition = 0
        UltraGridColumn71.Width = 127
        UltraGridColumn72.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn72.Header.Caption = "客戶"
        UltraGridColumn72.Header.VisiblePosition = 1
        UltraGridColumn73.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn73.Header.Caption = "醫師"
        UltraGridColumn73.Header.VisiblePosition = 2
        UltraGridColumn73.Width = 172
        UltraGridColumn74.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn74.Header.Caption = "訂單號碼"
        UltraGridColumn74.Header.VisiblePosition = 3
        UltraGridColumn74.Width = 101
        UltraGridColumn75.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn75.Header.Caption = "療程名稱"
        UltraGridColumn75.Header.VisiblePosition = 4
        UltraGridColumn75.Width = 304
        UltraGridColumn76.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn76.Header.Caption = "跟診起迄"
        UltraGridColumn76.Header.VisiblePosition = 5
        UltraGridColumn76.Width = 135
        UltraGridColumn77.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance66.TextHAlignAsString = "Right"
        UltraGridColumn77.CellAppearance = Appearance66
        UltraGridColumn77.Format = "#,##0.#"
        Appearance67.TextHAlignAsString = "Right"
        UltraGridColumn77.Header.Appearance = Appearance67
        UltraGridColumn77.Header.Caption = "跟診時數"
        UltraGridColumn77.Header.VisiblePosition = 6
        UltraGridColumn77.Width = 95
        UltraGridColumn78.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance68.TextHAlignAsString = "Center"
        UltraGridColumn78.Header.Appearance = Appearance68
        UltraGridColumn78.Header.Caption = "己審核"
        UltraGridColumn78.Header.VisiblePosition = 7
        UltraGridColumn79.Header.VisiblePosition = 8
        UltraGridBand5.Columns.AddRange(New Object() {UltraGridColumn71, UltraGridColumn72, UltraGridColumn73, UltraGridColumn74, UltraGridColumn75, UltraGridColumn76, UltraGridColumn77, UltraGridColumn78, UltraGridColumn79})
        UltraGridBand5.Hidden = True
        UltraGridBand5.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance69.FontData.SizeInPoints = 11.0!
        UltraGridBand5.Override.CellAppearance = Appearance69
        Appearance70.FontData.SizeInPoints = 11.0!
        UltraGridBand5.Override.HeaderAppearance = Appearance70
        UltraGridColumn80.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance71.TextHAlignAsString = "Right"
        UltraGridColumn80.CellAppearance = Appearance71
        UltraGridColumn80.Header.Caption = ""
        UltraGridColumn80.Header.VisiblePosition = 0
        UltraGridColumn80.Width = 508
        UltraGridColumn81.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn81.Header.Caption = "療程名稱"
        UltraGridColumn81.Header.VisiblePosition = 1
        UltraGridColumn81.Width = 307
        UltraGridBand6.Columns.AddRange(New Object() {UltraGridColumn80, UltraGridColumn81})
        UltraGridBand6.Hidden = True
        UltraGridBand6.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance72.FontData.SizeInPoints = 11.0!
        UltraGridBand6.Override.CellAppearance = Appearance72
        Appearance73.FontData.SizeInPoints = 11.0!
        UltraGridBand6.Override.HeaderAppearance = Appearance73
        UltraGridColumn82.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn82.Header.Caption = "護理師"
        UltraGridColumn82.Header.VisiblePosition = 0
        UltraGridColumn82.Width = 153
        UltraGridColumn83.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance74.TextHAlignAsString = "Right"
        UltraGridColumn83.CellAppearance = Appearance74
        Appearance75.TextHAlignAsString = "Right"
        UltraGridColumn83.Header.Appearance = Appearance75
        UltraGridColumn83.Header.Caption = "跟診次數工獎"
        UltraGridColumn83.Header.VisiblePosition = 1
        UltraGridColumn83.Width = 119
        UltraGridColumn84.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance76.TextHAlignAsString = "Center"
        UltraGridColumn84.Header.Appearance = Appearance76
        UltraGridColumn84.Header.Caption = "己審核"
        UltraGridColumn84.Header.VisiblePosition = 2
        UltraGridColumn84.Width = 66
        UltraGridColumn85.Header.VisiblePosition = 3
        UltraGridBand7.Columns.AddRange(New Object() {UltraGridColumn82, UltraGridColumn83, UltraGridColumn84, UltraGridColumn85})
        UltraGridBand7.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance77.FontData.SizeInPoints = 11.0!
        UltraGridBand7.Override.CellAppearance = Appearance77
        Appearance78.FontData.SizeInPoints = 11.0!
        UltraGridBand7.Override.HeaderAppearance = Appearance78
        UltraGridColumn86.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn86.Header.Caption = "日期"
        UltraGridColumn86.Header.VisiblePosition = 0
        UltraGridColumn86.Width = 133
        UltraGridColumn87.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn87.Header.Caption = "客戶"
        UltraGridColumn87.Header.VisiblePosition = 1
        UltraGridColumn88.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn88.Header.Caption = "醫師"
        UltraGridColumn88.Header.VisiblePosition = 2
        UltraGridColumn88.Hidden = True
        UltraGridColumn88.Width = 173
        UltraGridColumn89.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn89.Header.Caption = "訂單編號"
        UltraGridColumn89.Header.VisiblePosition = 3
        UltraGridColumn89.Width = 107
        UltraGridColumn90.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn90.Header.Caption = "服務名稱"
        UltraGridColumn90.Header.VisiblePosition = 4
        UltraGridColumn90.Width = 175
        UltraGridColumn91.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn91.Header.Caption = "單位"
        UltraGridColumn91.Header.VisiblePosition = 5
        UltraGridColumn91.Width = 80
        UltraGridColumn92.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance79.TextHAlignAsString = "Right"
        UltraGridColumn92.CellAppearance = Appearance79
        UltraGridColumn92.Format = "#,##0"
        Appearance80.TextHAlignAsString = "Right"
        UltraGridColumn92.Header.Appearance = Appearance80
        UltraGridColumn92.Header.Caption = "單位獎金"
        UltraGridColumn92.Header.VisiblePosition = 6
        UltraGridColumn93.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance81.TextHAlignAsString = "Right"
        UltraGridColumn93.CellAppearance = Appearance81
        UltraGridColumn93.Format = "#,##0"
        Appearance82.TextHAlignAsString = "Right"
        UltraGridColumn93.Header.Appearance = Appearance82
        UltraGridColumn93.Header.Caption = "跟診次數"
        UltraGridColumn93.Header.VisiblePosition = 7
        UltraGridColumn93.Width = 81
        UltraGridColumn94.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        Appearance83.TextHAlignAsString = "Right"
        UltraGridColumn94.CellAppearance = Appearance83
        UltraGridColumn94.Format = "#,##0"
        Appearance84.TextHAlignAsString = "Right"
        UltraGridColumn94.Header.Appearance = Appearance84
        UltraGridColumn94.Header.Caption = "工獎"
        UltraGridColumn94.Header.VisiblePosition = 8
        UltraGridColumn94.Width = 103
        UltraGridColumn95.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn95.Header.Caption = "己審核"
        UltraGridColumn95.Header.VisiblePosition = 9
        UltraGridColumn95.Width = 68
        UltraGridBand8.Columns.AddRange(New Object() {UltraGridColumn86, UltraGridColumn87, UltraGridColumn88, UltraGridColumn89, UltraGridColumn90, UltraGridColumn91, UltraGridColumn92, UltraGridColumn93, UltraGridColumn94, UltraGridColumn95})
        UltraGridBand8.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
        Appearance85.FontData.SizeInPoints = 11.0!
        UltraGridBand8.Override.CellAppearance = Appearance85
        Appearance86.FontData.SizeInPoints = 11.0!
        UltraGridBand8.Override.HeaderAppearance = Appearance86
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand2)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand3)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand4)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand5)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand6)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand7)
        Me.grdResult.DisplayLayout.BandsSerializer.Add(UltraGridBand8)
        Me.grdResult.DisplayLayout.InterBandSpacing = 10
        Appearance9.BackColor = System.Drawing.Color.Transparent
        Me.grdResult.DisplayLayout.Override.CardAreaAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance10.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance10.ForeColor = System.Drawing.Color.Black
        Appearance10.TextHAlignAsString = "Left"
        Appearance10.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        Me.grdResult.DisplayLayout.Override.HeaderAppearance = Appearance10
        Appearance11.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance12.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance12.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Me.grdResult.DisplayLayout.Override.RowSelectorAppearance = Appearance12
        Me.grdResult.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdResult.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance13.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance13.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance13.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance13.ForeColor = System.Drawing.Color.Black
        Me.grdResult.DisplayLayout.Override.SelectedRowAppearance = Appearance13
        Me.grdResult.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdResult.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdResult.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.grdResult.Location = New System.Drawing.Point(0, 33)
        Me.grdResult.Name = "grdResult"
        Me.grdResult.Size = New System.Drawing.Size(1186, 462)
        Me.grdResult.TabIndex = 12
        '
        'bwLoad
        '
        '
        'lblTitle
        '
        Appearance17.TextHAlignAsString = "Center"
        Appearance17.TextVAlignAsString = "Middle"
        Me.lblTitle.Appearance = Appearance17
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(1186, 33)
        Me.lblTitle.TabIndex = 17
        Me.lblTitle.Text = "護理師跟診統計"
        '
        'uc護理師跟診統計
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.grdResult)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "uc護理師跟診統計"
        Me.Size = New System.Drawing.Size(1186, 495)
        CType(Me.dsNurse, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdResult, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dsNurse As UltraDataSource
    Friend WithEvents grdResult As UltraGrid
    Friend WithEvents bwLoad As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblTitle As Infragistics.Win.Misc.UltraLabel
End Class
