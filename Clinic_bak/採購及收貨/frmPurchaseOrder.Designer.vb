<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPurchaseOrder
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim UltraDataColumn1 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pkey")
        Dim UltraDataColumn2 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pos_no")
        Dim UltraDataColumn3 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_no")
        Dim UltraDataColumn4 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sup_prod_no")
        Dim UltraDataColumn5 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_name")
        Dim UltraDataColumn6 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_spec")
        Dim UltraDataColumn7 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("prod_unit")
        Dim UltraDataColumn8 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("unit_price")
        Dim UltraDataColumn9 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("qty")
        Dim UltraDataColumn10 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("sub_total")
        Dim UltraDataColumn11 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("discount")
        Dim UltraDataColumn12 As Infragistics.Win.UltraWinDataSource.UltraDataColumn = New Infragistics.Win.UltraWinDataSource.UltraDataColumn("pos_price")
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuClose")
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuModify")
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuPrint")
        Dim Appearance39 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ValueListItem1057 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1058 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1059 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1060 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1061 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1062 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1063 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1064 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1065 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1066 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1067 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1068 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1069 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1070 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1071 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1072 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1073 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1074 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1075 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1076 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1077 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1078 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1079 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1080 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1081 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1082 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1083 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1084 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1085 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1086 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1087 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1088 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1089 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1090 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1091 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1092 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1093 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1094 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1095 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1096 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1097 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1098 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1099 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1100 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1101 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1102 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1103 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1104 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1009 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1010 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1011 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1012 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1013 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1014 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1015 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1016 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1017 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1018 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1019 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1020 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1021 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1022 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1023 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1024 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1025 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1026 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1027 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1028 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1029 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1030 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1031 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1032 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1033 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1034 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1035 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1036 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1037 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1038 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1039 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1040 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1041 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1042 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1043 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1044 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1045 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1046 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1047 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1048 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1049 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1050 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1051 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1052 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1053 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1054 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1055 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1056 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem961 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem962 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem963 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem964 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem965 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem966 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem967 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem968 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem969 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem970 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem971 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem972 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem973 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem974 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem975 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem976 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem977 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem978 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem979 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem980 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem981 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem982 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem983 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem984 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem985 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem986 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem987 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem988 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem989 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem990 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem991 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem992 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem993 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem994 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem995 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem996 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem997 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem998 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem999 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1000 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1001 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1002 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1003 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1004 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1005 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1006 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1007 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1008 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem913 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem914 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem915 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem916 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem917 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem918 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem919 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem920 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem921 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem922 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem923 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem924 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem925 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem926 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem927 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem928 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem929 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem930 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem931 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem932 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem933 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem934 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem935 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem936 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem937 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem938 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem939 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem940 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem941 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem942 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem943 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem944 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem945 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem946 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem947 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem948 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem949 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem950 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem951 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem952 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem953 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem954 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem955 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem956 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem957 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem958 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem959 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem960 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem865 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem866 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem867 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem868 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem869 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem870 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem871 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem872 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem873 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem874 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem875 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem876 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem877 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem878 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem879 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem880 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem881 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem882 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem883 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem884 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem885 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem886 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem887 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem888 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem889 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem890 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem891 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem892 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem893 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem894 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem895 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem896 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem897 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem898 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem899 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem900 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem901 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem902 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem903 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem904 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem905 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem906 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem907 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem908 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem909 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem910 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem911 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem912 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem817 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem818 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem819 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem820 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem821 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem822 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem823 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem824 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem825 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem826 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem827 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem828 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem829 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem830 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem831 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem832 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem833 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem834 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem835 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem836 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem837 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem838 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem839 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem840 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem841 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem842 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem843 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem844 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem845 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem846 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem847 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem848 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem849 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem850 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem851 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem852 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem853 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem854 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem855 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem856 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem857 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem858 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem859 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem860 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem861 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem862 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem863 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem864 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem769 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem770 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem771 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem772 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem773 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem774 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem775 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem776 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem777 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem778 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem779 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem780 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem781 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem782 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem783 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem784 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem785 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem786 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem787 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem788 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem789 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem790 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem791 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem792 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem793 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem794 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem795 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem796 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem797 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem798 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem799 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem800 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem801 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem802 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem803 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem804 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem805 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem806 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem807 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem808 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem809 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem810 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem811 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem812 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem813 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem814 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem815 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem816 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem721 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem722 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem723 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem724 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem725 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem726 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem727 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem728 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem729 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem730 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem731 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem732 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem733 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem734 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem735 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem736 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem737 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem738 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem739 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem740 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem741 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem742 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem743 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem744 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem745 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem746 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem747 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem748 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem749 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem750 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem751 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem752 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem753 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem754 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem755 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem756 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem757 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem758 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem759 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem760 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem761 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem762 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem763 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem764 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem765 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem766 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem767 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem768 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem673 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem674 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem675 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem676 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem677 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem678 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem679 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem680 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem681 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem682 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem683 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem684 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem685 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem686 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem687 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem688 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem689 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem690 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem691 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem692 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem693 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem694 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem695 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem696 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem697 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem698 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem699 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem700 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem701 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem702 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem703 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem704 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem705 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem706 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem707 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem708 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem709 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem710 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem711 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem712 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem713 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem714 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem715 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem716 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem717 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem718 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem719 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem720 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem625 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem626 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem627 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem628 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem629 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem630 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem631 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem632 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem633 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem634 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem635 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem636 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem637 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem638 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem639 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem640 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem641 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem642 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem643 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem644 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem645 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem646 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem647 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem648 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem649 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem650 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem651 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem652 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem653 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem654 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem655 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem656 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem657 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem658 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem659 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem660 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem661 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem662 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem663 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem664 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem665 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem666 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem667 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem668 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem669 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem670 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem671 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem672 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem577 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem578 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem579 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem580 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem581 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem582 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem583 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem584 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem585 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem586 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem587 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem588 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem589 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem590 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem591 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem592 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem593 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem594 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem595 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem596 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem597 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem598 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem599 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem600 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem601 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem602 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem603 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem604 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem605 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem606 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem607 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem608 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem609 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem610 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem611 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem612 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem613 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem614 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem615 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem616 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem617 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem618 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem619 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem620 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem621 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem622 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem623 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem624 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem529 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem530 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem531 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem532 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem533 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem534 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem535 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem536 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem537 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem538 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem539 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem540 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem541 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem542 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem543 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem544 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem545 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem546 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem547 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem548 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem549 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem550 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem551 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem552 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem553 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem554 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem555 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem556 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem557 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem558 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem559 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem560 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem561 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem562 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem563 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem564 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem565 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem566 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem567 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem568 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem569 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem570 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem571 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem572 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem573 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem574 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem575 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem576 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem481 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem482 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem483 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem484 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem485 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem486 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem487 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem488 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem489 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem490 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem491 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem492 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem493 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem494 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem495 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem496 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem497 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem498 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem499 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem500 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem501 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem502 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem503 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem504 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem505 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem506 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem507 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem508 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem509 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem510 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem511 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem512 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem513 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem514 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem515 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem516 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem517 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem518 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem519 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem520 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem521 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem522 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem523 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem524 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem525 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem526 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem527 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem528 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem433 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem434 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem435 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem436 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem437 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem438 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem439 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem440 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem441 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem442 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem443 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem444 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem445 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem446 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem447 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem448 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem449 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem450 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem451 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem452 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem453 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem454 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem455 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem456 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem457 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem458 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem459 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem460 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem461 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem462 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem463 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem464 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem465 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem466 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem467 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem468 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem469 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem470 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem471 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem472 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem473 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem474 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem475 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem476 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem477 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem478 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem479 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem480 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem385 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem386 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem387 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem388 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem389 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem390 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem391 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem392 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem393 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem394 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem395 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem396 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem397 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem398 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem399 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem400 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem401 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem402 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem403 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem404 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem405 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem406 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem407 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem408 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem409 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem410 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem411 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem412 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem413 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem414 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem415 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem416 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem417 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem418 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem419 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem420 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem421 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem422 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem423 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem424 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem425 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem426 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem427 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem428 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem429 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem430 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem431 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem432 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem337 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem338 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem339 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem340 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem341 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem342 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem343 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem344 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem345 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem346 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem347 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem348 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem349 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem350 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem351 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem352 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem353 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem354 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem355 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem356 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem357 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem358 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem359 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem360 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem361 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem362 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem363 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem364 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem365 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem366 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem367 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem368 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem369 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem370 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem371 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem372 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem373 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem374 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem375 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem376 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem377 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem378 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem379 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem380 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem381 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem382 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem383 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem384 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem289 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem290 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem291 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem292 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem293 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem294 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem295 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem296 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem297 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem298 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem299 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem300 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem301 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem302 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem303 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem304 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem305 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem306 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem307 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem308 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem309 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem310 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem311 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem312 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem313 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem314 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem315 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem316 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem317 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem318 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem319 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem320 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem321 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem322 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem323 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem324 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem325 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem326 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem327 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem328 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem329 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem330 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem331 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem332 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem333 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem334 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem335 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem336 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem241 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem242 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem243 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem244 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem245 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem246 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem247 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem248 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem249 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem250 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem251 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem252 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem253 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem254 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem255 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem256 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem257 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem258 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem259 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem260 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem261 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem262 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem263 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem264 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem265 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem266 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem267 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem268 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem269 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem270 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem271 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem272 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem273 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem274 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem275 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem276 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem277 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem278 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem279 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem280 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem281 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem282 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem283 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem284 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem285 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem286 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem287 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem288 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem193 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem194 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem195 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem196 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem197 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem198 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem199 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem200 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem201 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem202 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem203 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem204 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem205 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem206 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem207 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem208 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem209 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem210 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem211 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem212 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem213 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem214 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem215 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem216 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem217 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem218 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem219 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem220 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem221 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem222 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem223 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem224 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem225 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem226 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem227 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem228 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem229 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem230 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem231 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem232 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem233 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem234 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem235 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem236 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem237 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem238 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem239 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem240 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem145 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem146 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem147 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem148 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem149 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem150 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem151 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem152 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem153 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem154 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem155 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem156 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem157 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem158 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem159 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem160 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem161 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem162 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem163 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem164 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem165 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem166 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem167 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem168 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem169 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem170 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem171 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem172 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem173 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem174 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem175 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem176 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem177 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem178 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem179 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem180 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem181 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem182 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem183 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem184 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem185 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem186 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem187 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem188 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem189 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem190 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem191 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem192 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem1 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem2 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem3 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem4 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem5 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem6 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem7 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem8 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem9 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem10 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem11 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem12 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem13 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem14 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem15 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem16 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem17 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem18 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem19 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem20 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem21 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem22 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem23 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem24 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem25 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem26 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem27 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem28 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem29 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem30 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem31 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem32 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem33 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem34 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem35 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem36 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem37 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem38 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem39 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem40 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem41 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem42 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem43 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem44 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem45 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem46 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem47 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem48 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem49 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem50 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem51 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem52 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem53 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem54 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem55 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem56 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem57 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem58 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem59 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem60 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem61 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem62 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem63 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem64 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem65 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem66 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem67 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem68 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem69 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem70 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem71 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem72 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem73 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem74 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem75 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem76 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem77 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem78 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem79 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem80 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem81 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem82 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem83 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem84 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem85 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem86 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem87 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem88 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem89 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem90 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem91 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem92 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem93 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem94 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem95 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem96 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem97 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem98 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem99 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem100 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem101 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem102 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem103 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem104 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem105 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem106 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem107 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem108 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem109 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem110 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem111 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem112 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem113 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem114 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem115 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem116 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem117 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem118 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem119 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem120 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem121 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem122 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem123 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem124 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem125 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem126 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem127 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem128 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem129 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem130 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem131 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem132 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem133 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem134 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem135 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem136 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem137 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem138 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem139 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem140 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem141 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem142 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem143 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim ValueListItem144 As Infragistics.Win.ValueListItem = New Infragistics.Win.ValueListItem()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("pos_items", -1)
        Dim UltraGridColumn1 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pkey")
        Dim UltraGridColumn2 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pos_no")
        Dim UltraGridColumn3 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_no")
        Dim UltraGridColumn4 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sup_prod_no")
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn5 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_name")
        Dim UltraGridColumn6 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_spec")
        Dim UltraGridColumn7 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("prod_unit")
        Dim UltraGridColumn8 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("unit_price")
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn9 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("qty")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn10 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("sub_total")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn11 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("discount")
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim UltraGridColumn12 As Infragistics.Win.UltraWinGrid.UltraGridColumn = New Infragistics.Win.UltraWinGrid.UltraGridColumn("pos_price")
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance33 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance34 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance35 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance36 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance37 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance38 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPurchaseOrder))
        Me.UltraDataSource1 = New Infragistics.Win.UltraWinDataSource.UltraDataSource(Me.components)
        Me.UltraCalcManager1 = New Infragistics.Win.UltraWinCalcManager.UltraCalcManager(Me.components)
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Right = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Left = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Top = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.UltraPanel1 = New Infragistics.Win.Misc.UltraPanel()
        Me.TimeComboBox1 = New Clinic13.TimeComboBox()
        Me.grdPosItems = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.txtTotalPrice = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblTotalPrice = New Infragistics.Win.Misc.UltraLabel()
        Me.txtItemCount = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel15 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnRemoveItem = New Infragistics.Win.Misc.UltraButton()
        Me.btnAddItem = New Infragistics.Win.Misc.UltraButton()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtComment = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.txtContactEmail = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel10 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtContactPhoneExt = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel9 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtContactPhone = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel8 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtContact = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.txtSupOrderNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtSupName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.btnSelect = New Infragistics.Win.Misc.UltraButton()
        Me.txtSupNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.dtpReqDate = New Infragistics.Win.UltraWinEditors.UltraDateTimeEditor()
        Me.UltraLabel7 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtUpdateName = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.txtUpdateDate = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.txtPosNo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.TableAdapterManager1 = New Clinic13.clinicDataSetTableAdapters.TableAdapterManager()
        Me.bwUpdate = New System.ComponentModel.BackgroundWorker()
        Me.bwLoadPosItems = New System.ComponentModel.BackgroundWorker()
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.UltraPanel1.ClientArea.SuspendLayout()
        Me.UltraPanel1.SuspendLayout()
        CType(Me.TimeComboBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdPosItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        Me.Panel7.SuspendLayout()
        CType(Me.txtTotalPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtItemCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        CType(Me.txtComment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        CType(Me.txtContactEmail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtContactPhoneExt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtContactPhone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtContact, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel10.SuspendLayout()
        CType(Me.txtSupOrderNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSupName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSupNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.dtpReqDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel9.SuspendLayout()
        CType(Me.txtUpdateName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUpdateDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPosNo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraDataSource1
        '
        UltraDataColumn1.DataType = GetType(System.Guid)
        UltraDataColumn8.DataType = GetType(Double)
        UltraDataColumn9.DataType = GetType(Integer)
        UltraDataColumn10.DataType = GetType(Double)
        UltraDataColumn11.DataType = GetType(Integer)
        UltraDataColumn12.DataType = GetType(Integer)
        Me.UltraDataSource1.Band.Columns.AddRange(New Object() {UltraDataColumn1, UltraDataColumn2, UltraDataColumn3, UltraDataColumn4, UltraDataColumn5, UltraDataColumn6, UltraDataColumn7, UltraDataColumn8, UltraDataColumn9, UltraDataColumn10, UltraDataColumn11, UltraDataColumn12})
        Me.UltraDataSource1.Band.Key = "pos_items"
        '
        'UltraCalcManager1
        '
        Me.UltraCalcManager1.ContainingControl = Me
        '
        '_frmPurchaseOrder_Toolbars_Dock_Area_Right
        '
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Right.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Right.BackColor = System.Drawing.SystemColors.Control
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Right.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Right
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Right.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPurchaseOrder_Toolbars_Dock_Area_Right, "_frmPurchaseOrder_Toolbars_Dock_Area_Right")
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Right.Name = "_frmPurchaseOrder_Toolbars_Dock_Area_Right"
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Right.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainer = Me
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ShowFullMenusDelay = 500
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.IsMainMenuBar = True
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool3, ButtonTool5})
        resources.ApplyResources(Appearance21.FontData, "Appearance21.FontData")
        resources.ApplyResources(Appearance21, "Appearance21")
        Appearance21.ForceApplyResources = "FontData|"
        UltraToolbar1.Settings.Appearance = Appearance21
        resources.ApplyResources(UltraToolbar1, "UltraToolbar1")
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        Appearance22.Image = Global.Clinic13.My.Resources.Resources.PurpleSquare
        resources.ApplyResources(Appearance22.FontData, "Appearance22.FontData")
        resources.ApplyResources(Appearance22, "Appearance22")
        Appearance22.ForceApplyResources = "FontData|"
        ButtonTool2.SharedPropsInternal.AppearancesSmall.Appearance = Appearance22
        resources.ApplyResources(ButtonTool2.SharedPropsInternal, "ButtonTool2.SharedPropsInternal")
        ButtonTool2.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool2.ForceApplyResources = "SharedPropsInternal"
        Appearance23.Image = Global.Clinic13.My.Resources.Resources.TaskDialog
        resources.ApplyResources(Appearance23.FontData, "Appearance23.FontData")
        resources.ApplyResources(Appearance23, "Appearance23")
        Appearance23.ForceApplyResources = "FontData|"
        ButtonTool4.SharedPropsInternal.AppearancesSmall.Appearance = Appearance23
        resources.ApplyResources(ButtonTool4.SharedPropsInternal, "ButtonTool4.SharedPropsInternal")
        ButtonTool4.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool4.ForceApplyResources = "SharedPropsInternal"
        Appearance39.Image = CType(resources.GetObject("Appearance39.Image"), Object)
        resources.ApplyResources(Appearance39.FontData, "Appearance39.FontData")
        resources.ApplyResources(Appearance39, "Appearance39")
        Appearance39.ForceApplyResources = "FontData|"
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance39
        resources.ApplyResources(ButtonTool6.SharedPropsInternal, "ButtonTool6.SharedPropsInternal")
        ButtonTool6.SharedPropsInternal.DisplayStyle = Infragistics.Win.UltraWinToolbars.ToolDisplayStyle.ImageAndText
        ButtonTool6.ForceApplyResources = "SharedPropsInternal"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool2, ButtonTool4, ButtonTool6})
        '
        '_frmPurchaseOrder_Toolbars_Dock_Area_Left
        '
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Left.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Left.BackColor = System.Drawing.SystemColors.Control
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Left.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Left
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Left.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPurchaseOrder_Toolbars_Dock_Area_Left, "_frmPurchaseOrder_Toolbars_Dock_Area_Left")
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Left.Name = "_frmPurchaseOrder_Toolbars_Dock_Area_Left"
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Left.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPurchaseOrder_Toolbars_Dock_Area_Bottom
        '
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom, "_frmPurchaseOrder_Toolbars_Dock_Area_Bottom")
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom.Name = "_frmPurchaseOrder_Toolbars_Dock_Area_Bottom"
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        '_frmPurchaseOrder_Toolbars_Dock_Area_Top
        '
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Top.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Top.BackColor = System.Drawing.SystemColors.Control
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Top.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Top
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Top.ForeColor = System.Drawing.SystemColors.ControlText
        resources.ApplyResources(Me._frmPurchaseOrder_Toolbars_Dock_Area_Top, "_frmPurchaseOrder_Toolbars_Dock_Area_Top")
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Top.Name = "_frmPurchaseOrder_Toolbars_Dock_Area_Top"
        Me._frmPurchaseOrder_Toolbars_Dock_Area_Top.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackgroundImage = Global.Clinic13.My.Resources.Resources._046
        resources.ApplyResources(Me.TableLayoutPanel1, "TableLayoutPanel1")
        Me.TableLayoutPanel1.Controls.Add(Me.UltraPanel1, 1, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        '
        'UltraPanel1
        '
        '
        'UltraPanel1.ClientArea
        '
        Me.UltraPanel1.ClientArea.Controls.Add(Me.TimeComboBox1)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.grdPosItems)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.Panel6)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.Panel5)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.Panel8)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.Panel2)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.Panel4)
        Me.UltraPanel1.ClientArea.Controls.Add(Me.Panel9)
        resources.ApplyResources(Me.UltraPanel1, "UltraPanel1")
        Me.UltraPanel1.Name = "UltraPanel1"
        '
        'TimeComboBox1
        '
        Me.TimeComboBox1.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        resources.ApplyResources(Me.TimeComboBox1, "TimeComboBox1")
        Me.TimeComboBox1.hour = 12
        ValueListItem1057.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem1057, "ValueListItem1057")
        ValueListItem1057.ForceApplyResources = ""
        ValueListItem1058.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem1058, "ValueListItem1058")
        ValueListItem1058.ForceApplyResources = ""
        ValueListItem1059.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem1059, "ValueListItem1059")
        ValueListItem1059.ForceApplyResources = ""
        ValueListItem1060.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem1060, "ValueListItem1060")
        ValueListItem1060.ForceApplyResources = ""
        ValueListItem1061.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem1061, "ValueListItem1061")
        ValueListItem1061.ForceApplyResources = ""
        ValueListItem1062.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem1062, "ValueListItem1062")
        ValueListItem1062.ForceApplyResources = ""
        ValueListItem1063.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem1063, "ValueListItem1063")
        ValueListItem1063.ForceApplyResources = ""
        ValueListItem1064.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem1064, "ValueListItem1064")
        ValueListItem1064.ForceApplyResources = ""
        ValueListItem1065.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem1065, "ValueListItem1065")
        ValueListItem1065.ForceApplyResources = ""
        ValueListItem1066.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem1066, "ValueListItem1066")
        ValueListItem1066.ForceApplyResources = ""
        ValueListItem1067.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem1067, "ValueListItem1067")
        ValueListItem1067.ForceApplyResources = ""
        ValueListItem1068.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem1068, "ValueListItem1068")
        ValueListItem1068.ForceApplyResources = ""
        ValueListItem1069.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem1069, "ValueListItem1069")
        ValueListItem1069.ForceApplyResources = ""
        ValueListItem1070.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem1070, "ValueListItem1070")
        ValueListItem1070.ForceApplyResources = ""
        ValueListItem1071.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem1071, "ValueListItem1071")
        ValueListItem1071.ForceApplyResources = ""
        ValueListItem1072.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem1072, "ValueListItem1072")
        ValueListItem1072.ForceApplyResources = ""
        ValueListItem1073.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem1073, "ValueListItem1073")
        ValueListItem1073.ForceApplyResources = ""
        ValueListItem1074.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem1074, "ValueListItem1074")
        ValueListItem1074.ForceApplyResources = ""
        ValueListItem1075.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem1075, "ValueListItem1075")
        ValueListItem1075.ForceApplyResources = ""
        ValueListItem1076.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem1076, "ValueListItem1076")
        ValueListItem1076.ForceApplyResources = ""
        ValueListItem1077.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem1077, "ValueListItem1077")
        ValueListItem1077.ForceApplyResources = ""
        ValueListItem1078.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem1078, "ValueListItem1078")
        ValueListItem1078.ForceApplyResources = ""
        ValueListItem1079.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem1079, "ValueListItem1079")
        ValueListItem1079.ForceApplyResources = ""
        ValueListItem1080.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem1080, "ValueListItem1080")
        ValueListItem1080.ForceApplyResources = ""
        ValueListItem1081.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem1081, "ValueListItem1081")
        ValueListItem1081.ForceApplyResources = ""
        ValueListItem1082.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem1082, "ValueListItem1082")
        ValueListItem1082.ForceApplyResources = ""
        ValueListItem1083.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem1083, "ValueListItem1083")
        ValueListItem1083.ForceApplyResources = ""
        ValueListItem1084.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem1084, "ValueListItem1084")
        ValueListItem1084.ForceApplyResources = ""
        ValueListItem1085.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem1085, "ValueListItem1085")
        ValueListItem1085.ForceApplyResources = ""
        ValueListItem1086.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem1086, "ValueListItem1086")
        ValueListItem1086.ForceApplyResources = ""
        ValueListItem1087.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem1087, "ValueListItem1087")
        ValueListItem1087.ForceApplyResources = ""
        ValueListItem1088.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem1088, "ValueListItem1088")
        ValueListItem1088.ForceApplyResources = ""
        ValueListItem1089.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem1089, "ValueListItem1089")
        ValueListItem1089.ForceApplyResources = ""
        ValueListItem1090.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem1090, "ValueListItem1090")
        ValueListItem1090.ForceApplyResources = ""
        ValueListItem1091.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem1091, "ValueListItem1091")
        ValueListItem1091.ForceApplyResources = ""
        ValueListItem1092.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem1092, "ValueListItem1092")
        ValueListItem1092.ForceApplyResources = ""
        ValueListItem1093.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem1093, "ValueListItem1093")
        ValueListItem1093.ForceApplyResources = ""
        ValueListItem1094.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem1094, "ValueListItem1094")
        ValueListItem1094.ForceApplyResources = ""
        ValueListItem1095.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem1095, "ValueListItem1095")
        ValueListItem1095.ForceApplyResources = ""
        ValueListItem1096.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem1096, "ValueListItem1096")
        ValueListItem1096.ForceApplyResources = ""
        ValueListItem1097.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem1097, "ValueListItem1097")
        ValueListItem1097.ForceApplyResources = ""
        ValueListItem1098.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem1098, "ValueListItem1098")
        ValueListItem1098.ForceApplyResources = ""
        ValueListItem1099.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem1099, "ValueListItem1099")
        ValueListItem1099.ForceApplyResources = ""
        ValueListItem1100.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem1100, "ValueListItem1100")
        ValueListItem1100.ForceApplyResources = ""
        ValueListItem1101.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem1101, "ValueListItem1101")
        ValueListItem1101.ForceApplyResources = ""
        ValueListItem1102.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem1102, "ValueListItem1102")
        ValueListItem1102.ForceApplyResources = ""
        ValueListItem1103.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem1103, "ValueListItem1103")
        ValueListItem1103.ForceApplyResources = ""
        ValueListItem1104.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem1104, "ValueListItem1104")
        ValueListItem1104.ForceApplyResources = ""
        ValueListItem1009.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem1009, "ValueListItem1009")
        ValueListItem1009.ForceApplyResources = ""
        ValueListItem1010.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem1010, "ValueListItem1010")
        ValueListItem1010.ForceApplyResources = ""
        ValueListItem1011.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem1011, "ValueListItem1011")
        ValueListItem1011.ForceApplyResources = ""
        ValueListItem1012.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem1012, "ValueListItem1012")
        ValueListItem1012.ForceApplyResources = ""
        ValueListItem1013.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem1013, "ValueListItem1013")
        ValueListItem1013.ForceApplyResources = ""
        ValueListItem1014.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem1014, "ValueListItem1014")
        ValueListItem1014.ForceApplyResources = ""
        ValueListItem1015.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem1015, "ValueListItem1015")
        ValueListItem1015.ForceApplyResources = ""
        ValueListItem1016.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem1016, "ValueListItem1016")
        ValueListItem1016.ForceApplyResources = ""
        ValueListItem1017.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem1017, "ValueListItem1017")
        ValueListItem1017.ForceApplyResources = ""
        ValueListItem1018.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem1018, "ValueListItem1018")
        ValueListItem1018.ForceApplyResources = ""
        ValueListItem1019.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem1019, "ValueListItem1019")
        ValueListItem1019.ForceApplyResources = ""
        ValueListItem1020.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem1020, "ValueListItem1020")
        ValueListItem1020.ForceApplyResources = ""
        ValueListItem1021.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem1021, "ValueListItem1021")
        ValueListItem1021.ForceApplyResources = ""
        ValueListItem1022.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem1022, "ValueListItem1022")
        ValueListItem1022.ForceApplyResources = ""
        ValueListItem1023.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem1023, "ValueListItem1023")
        ValueListItem1023.ForceApplyResources = ""
        ValueListItem1024.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem1024, "ValueListItem1024")
        ValueListItem1024.ForceApplyResources = ""
        ValueListItem1025.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem1025, "ValueListItem1025")
        ValueListItem1025.ForceApplyResources = ""
        ValueListItem1026.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem1026, "ValueListItem1026")
        ValueListItem1026.ForceApplyResources = ""
        ValueListItem1027.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem1027, "ValueListItem1027")
        ValueListItem1027.ForceApplyResources = ""
        ValueListItem1028.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem1028, "ValueListItem1028")
        ValueListItem1028.ForceApplyResources = ""
        ValueListItem1029.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem1029, "ValueListItem1029")
        ValueListItem1029.ForceApplyResources = ""
        ValueListItem1030.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem1030, "ValueListItem1030")
        ValueListItem1030.ForceApplyResources = ""
        ValueListItem1031.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem1031, "ValueListItem1031")
        ValueListItem1031.ForceApplyResources = ""
        ValueListItem1032.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem1032, "ValueListItem1032")
        ValueListItem1032.ForceApplyResources = ""
        ValueListItem1033.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem1033, "ValueListItem1033")
        ValueListItem1033.ForceApplyResources = ""
        ValueListItem1034.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem1034, "ValueListItem1034")
        ValueListItem1034.ForceApplyResources = ""
        ValueListItem1035.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem1035, "ValueListItem1035")
        ValueListItem1035.ForceApplyResources = ""
        ValueListItem1036.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem1036, "ValueListItem1036")
        ValueListItem1036.ForceApplyResources = ""
        ValueListItem1037.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem1037, "ValueListItem1037")
        ValueListItem1037.ForceApplyResources = ""
        ValueListItem1038.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem1038, "ValueListItem1038")
        ValueListItem1038.ForceApplyResources = ""
        ValueListItem1039.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem1039, "ValueListItem1039")
        ValueListItem1039.ForceApplyResources = ""
        ValueListItem1040.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem1040, "ValueListItem1040")
        ValueListItem1040.ForceApplyResources = ""
        ValueListItem1041.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem1041, "ValueListItem1041")
        ValueListItem1041.ForceApplyResources = ""
        ValueListItem1042.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem1042, "ValueListItem1042")
        ValueListItem1042.ForceApplyResources = ""
        ValueListItem1043.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem1043, "ValueListItem1043")
        ValueListItem1043.ForceApplyResources = ""
        ValueListItem1044.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem1044, "ValueListItem1044")
        ValueListItem1044.ForceApplyResources = ""
        ValueListItem1045.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem1045, "ValueListItem1045")
        ValueListItem1045.ForceApplyResources = ""
        ValueListItem1046.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem1046, "ValueListItem1046")
        ValueListItem1046.ForceApplyResources = ""
        ValueListItem1047.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem1047, "ValueListItem1047")
        ValueListItem1047.ForceApplyResources = ""
        ValueListItem1048.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem1048, "ValueListItem1048")
        ValueListItem1048.ForceApplyResources = ""
        ValueListItem1049.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem1049, "ValueListItem1049")
        ValueListItem1049.ForceApplyResources = ""
        ValueListItem1050.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem1050, "ValueListItem1050")
        ValueListItem1050.ForceApplyResources = ""
        ValueListItem1051.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem1051, "ValueListItem1051")
        ValueListItem1051.ForceApplyResources = ""
        ValueListItem1052.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem1052, "ValueListItem1052")
        ValueListItem1052.ForceApplyResources = ""
        ValueListItem1053.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem1053, "ValueListItem1053")
        ValueListItem1053.ForceApplyResources = ""
        ValueListItem1054.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem1054, "ValueListItem1054")
        ValueListItem1054.ForceApplyResources = ""
        ValueListItem1055.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem1055, "ValueListItem1055")
        ValueListItem1055.ForceApplyResources = ""
        ValueListItem1056.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem1056, "ValueListItem1056")
        ValueListItem1056.ForceApplyResources = ""
        ValueListItem961.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem961, "ValueListItem961")
        ValueListItem961.ForceApplyResources = ""
        ValueListItem962.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem962, "ValueListItem962")
        ValueListItem962.ForceApplyResources = ""
        ValueListItem963.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem963, "ValueListItem963")
        ValueListItem963.ForceApplyResources = ""
        ValueListItem964.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem964, "ValueListItem964")
        ValueListItem964.ForceApplyResources = ""
        ValueListItem965.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem965, "ValueListItem965")
        ValueListItem965.ForceApplyResources = ""
        ValueListItem966.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem966, "ValueListItem966")
        ValueListItem966.ForceApplyResources = ""
        ValueListItem967.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem967, "ValueListItem967")
        ValueListItem967.ForceApplyResources = ""
        ValueListItem968.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem968, "ValueListItem968")
        ValueListItem968.ForceApplyResources = ""
        ValueListItem969.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem969, "ValueListItem969")
        ValueListItem969.ForceApplyResources = ""
        ValueListItem970.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem970, "ValueListItem970")
        ValueListItem970.ForceApplyResources = ""
        ValueListItem971.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem971, "ValueListItem971")
        ValueListItem971.ForceApplyResources = ""
        ValueListItem972.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem972, "ValueListItem972")
        ValueListItem972.ForceApplyResources = ""
        ValueListItem973.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem973, "ValueListItem973")
        ValueListItem973.ForceApplyResources = ""
        ValueListItem974.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem974, "ValueListItem974")
        ValueListItem974.ForceApplyResources = ""
        ValueListItem975.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem975, "ValueListItem975")
        ValueListItem975.ForceApplyResources = ""
        ValueListItem976.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem976, "ValueListItem976")
        ValueListItem976.ForceApplyResources = ""
        ValueListItem977.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem977, "ValueListItem977")
        ValueListItem977.ForceApplyResources = ""
        ValueListItem978.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem978, "ValueListItem978")
        ValueListItem978.ForceApplyResources = ""
        ValueListItem979.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem979, "ValueListItem979")
        ValueListItem979.ForceApplyResources = ""
        ValueListItem980.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem980, "ValueListItem980")
        ValueListItem980.ForceApplyResources = ""
        ValueListItem981.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem981, "ValueListItem981")
        ValueListItem981.ForceApplyResources = ""
        ValueListItem982.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem982, "ValueListItem982")
        ValueListItem982.ForceApplyResources = ""
        ValueListItem983.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem983, "ValueListItem983")
        ValueListItem983.ForceApplyResources = ""
        ValueListItem984.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem984, "ValueListItem984")
        ValueListItem984.ForceApplyResources = ""
        ValueListItem985.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem985, "ValueListItem985")
        ValueListItem985.ForceApplyResources = ""
        ValueListItem986.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem986, "ValueListItem986")
        ValueListItem986.ForceApplyResources = ""
        ValueListItem987.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem987, "ValueListItem987")
        ValueListItem987.ForceApplyResources = ""
        ValueListItem988.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem988, "ValueListItem988")
        ValueListItem988.ForceApplyResources = ""
        ValueListItem989.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem989, "ValueListItem989")
        ValueListItem989.ForceApplyResources = ""
        ValueListItem990.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem990, "ValueListItem990")
        ValueListItem990.ForceApplyResources = ""
        ValueListItem991.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem991, "ValueListItem991")
        ValueListItem991.ForceApplyResources = ""
        ValueListItem992.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem992, "ValueListItem992")
        ValueListItem992.ForceApplyResources = ""
        ValueListItem993.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem993, "ValueListItem993")
        ValueListItem993.ForceApplyResources = ""
        ValueListItem994.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem994, "ValueListItem994")
        ValueListItem994.ForceApplyResources = ""
        ValueListItem995.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem995, "ValueListItem995")
        ValueListItem995.ForceApplyResources = ""
        ValueListItem996.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem996, "ValueListItem996")
        ValueListItem996.ForceApplyResources = ""
        ValueListItem997.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem997, "ValueListItem997")
        ValueListItem997.ForceApplyResources = ""
        ValueListItem998.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem998, "ValueListItem998")
        ValueListItem998.ForceApplyResources = ""
        ValueListItem999.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem999, "ValueListItem999")
        ValueListItem999.ForceApplyResources = ""
        ValueListItem1000.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem1000, "ValueListItem1000")
        ValueListItem1000.ForceApplyResources = ""
        ValueListItem1001.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem1001, "ValueListItem1001")
        ValueListItem1001.ForceApplyResources = ""
        ValueListItem1002.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem1002, "ValueListItem1002")
        ValueListItem1002.ForceApplyResources = ""
        ValueListItem1003.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem1003, "ValueListItem1003")
        ValueListItem1003.ForceApplyResources = ""
        ValueListItem1004.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem1004, "ValueListItem1004")
        ValueListItem1004.ForceApplyResources = ""
        ValueListItem1005.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem1005, "ValueListItem1005")
        ValueListItem1005.ForceApplyResources = ""
        ValueListItem1006.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem1006, "ValueListItem1006")
        ValueListItem1006.ForceApplyResources = ""
        ValueListItem1007.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem1007, "ValueListItem1007")
        ValueListItem1007.ForceApplyResources = ""
        ValueListItem1008.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem1008, "ValueListItem1008")
        ValueListItem1008.ForceApplyResources = ""
        ValueListItem913.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem913, "ValueListItem913")
        ValueListItem913.ForceApplyResources = ""
        ValueListItem914.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem914, "ValueListItem914")
        ValueListItem914.ForceApplyResources = ""
        ValueListItem915.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem915, "ValueListItem915")
        ValueListItem915.ForceApplyResources = ""
        ValueListItem916.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem916, "ValueListItem916")
        ValueListItem916.ForceApplyResources = ""
        ValueListItem917.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem917, "ValueListItem917")
        ValueListItem917.ForceApplyResources = ""
        ValueListItem918.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem918, "ValueListItem918")
        ValueListItem918.ForceApplyResources = ""
        ValueListItem919.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem919, "ValueListItem919")
        ValueListItem919.ForceApplyResources = ""
        ValueListItem920.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem920, "ValueListItem920")
        ValueListItem920.ForceApplyResources = ""
        ValueListItem921.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem921, "ValueListItem921")
        ValueListItem921.ForceApplyResources = ""
        ValueListItem922.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem922, "ValueListItem922")
        ValueListItem922.ForceApplyResources = ""
        ValueListItem923.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem923, "ValueListItem923")
        ValueListItem923.ForceApplyResources = ""
        ValueListItem924.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem924, "ValueListItem924")
        ValueListItem924.ForceApplyResources = ""
        ValueListItem925.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem925, "ValueListItem925")
        ValueListItem925.ForceApplyResources = ""
        ValueListItem926.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem926, "ValueListItem926")
        ValueListItem926.ForceApplyResources = ""
        ValueListItem927.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem927, "ValueListItem927")
        ValueListItem927.ForceApplyResources = ""
        ValueListItem928.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem928, "ValueListItem928")
        ValueListItem928.ForceApplyResources = ""
        ValueListItem929.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem929, "ValueListItem929")
        ValueListItem929.ForceApplyResources = ""
        ValueListItem930.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem930, "ValueListItem930")
        ValueListItem930.ForceApplyResources = ""
        ValueListItem931.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem931, "ValueListItem931")
        ValueListItem931.ForceApplyResources = ""
        ValueListItem932.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem932, "ValueListItem932")
        ValueListItem932.ForceApplyResources = ""
        ValueListItem933.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem933, "ValueListItem933")
        ValueListItem933.ForceApplyResources = ""
        ValueListItem934.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem934, "ValueListItem934")
        ValueListItem934.ForceApplyResources = ""
        ValueListItem935.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem935, "ValueListItem935")
        ValueListItem935.ForceApplyResources = ""
        ValueListItem936.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem936, "ValueListItem936")
        ValueListItem936.ForceApplyResources = ""
        ValueListItem937.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem937, "ValueListItem937")
        ValueListItem937.ForceApplyResources = ""
        ValueListItem938.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem938, "ValueListItem938")
        ValueListItem938.ForceApplyResources = ""
        ValueListItem939.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem939, "ValueListItem939")
        ValueListItem939.ForceApplyResources = ""
        ValueListItem940.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem940, "ValueListItem940")
        ValueListItem940.ForceApplyResources = ""
        ValueListItem941.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem941, "ValueListItem941")
        ValueListItem941.ForceApplyResources = ""
        ValueListItem942.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem942, "ValueListItem942")
        ValueListItem942.ForceApplyResources = ""
        ValueListItem943.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem943, "ValueListItem943")
        ValueListItem943.ForceApplyResources = ""
        ValueListItem944.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem944, "ValueListItem944")
        ValueListItem944.ForceApplyResources = ""
        ValueListItem945.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem945, "ValueListItem945")
        ValueListItem945.ForceApplyResources = ""
        ValueListItem946.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem946, "ValueListItem946")
        ValueListItem946.ForceApplyResources = ""
        ValueListItem947.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem947, "ValueListItem947")
        ValueListItem947.ForceApplyResources = ""
        ValueListItem948.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem948, "ValueListItem948")
        ValueListItem948.ForceApplyResources = ""
        ValueListItem949.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem949, "ValueListItem949")
        ValueListItem949.ForceApplyResources = ""
        ValueListItem950.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem950, "ValueListItem950")
        ValueListItem950.ForceApplyResources = ""
        ValueListItem951.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem951, "ValueListItem951")
        ValueListItem951.ForceApplyResources = ""
        ValueListItem952.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem952, "ValueListItem952")
        ValueListItem952.ForceApplyResources = ""
        ValueListItem953.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem953, "ValueListItem953")
        ValueListItem953.ForceApplyResources = ""
        ValueListItem954.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem954, "ValueListItem954")
        ValueListItem954.ForceApplyResources = ""
        ValueListItem955.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem955, "ValueListItem955")
        ValueListItem955.ForceApplyResources = ""
        ValueListItem956.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem956, "ValueListItem956")
        ValueListItem956.ForceApplyResources = ""
        ValueListItem957.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem957, "ValueListItem957")
        ValueListItem957.ForceApplyResources = ""
        ValueListItem958.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem958, "ValueListItem958")
        ValueListItem958.ForceApplyResources = ""
        ValueListItem959.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem959, "ValueListItem959")
        ValueListItem959.ForceApplyResources = ""
        ValueListItem960.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem960, "ValueListItem960")
        ValueListItem960.ForceApplyResources = ""
        ValueListItem865.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem865, "ValueListItem865")
        ValueListItem865.ForceApplyResources = ""
        ValueListItem866.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem866, "ValueListItem866")
        ValueListItem866.ForceApplyResources = ""
        ValueListItem867.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem867, "ValueListItem867")
        ValueListItem867.ForceApplyResources = ""
        ValueListItem868.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem868, "ValueListItem868")
        ValueListItem868.ForceApplyResources = ""
        ValueListItem869.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem869, "ValueListItem869")
        ValueListItem869.ForceApplyResources = ""
        ValueListItem870.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem870, "ValueListItem870")
        ValueListItem870.ForceApplyResources = ""
        ValueListItem871.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem871, "ValueListItem871")
        ValueListItem871.ForceApplyResources = ""
        ValueListItem872.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem872, "ValueListItem872")
        ValueListItem872.ForceApplyResources = ""
        ValueListItem873.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem873, "ValueListItem873")
        ValueListItem873.ForceApplyResources = ""
        ValueListItem874.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem874, "ValueListItem874")
        ValueListItem874.ForceApplyResources = ""
        ValueListItem875.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem875, "ValueListItem875")
        ValueListItem875.ForceApplyResources = ""
        ValueListItem876.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem876, "ValueListItem876")
        ValueListItem876.ForceApplyResources = ""
        ValueListItem877.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem877, "ValueListItem877")
        ValueListItem877.ForceApplyResources = ""
        ValueListItem878.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem878, "ValueListItem878")
        ValueListItem878.ForceApplyResources = ""
        ValueListItem879.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem879, "ValueListItem879")
        ValueListItem879.ForceApplyResources = ""
        ValueListItem880.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem880, "ValueListItem880")
        ValueListItem880.ForceApplyResources = ""
        ValueListItem881.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem881, "ValueListItem881")
        ValueListItem881.ForceApplyResources = ""
        ValueListItem882.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem882, "ValueListItem882")
        ValueListItem882.ForceApplyResources = ""
        ValueListItem883.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem883, "ValueListItem883")
        ValueListItem883.ForceApplyResources = ""
        ValueListItem884.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem884, "ValueListItem884")
        ValueListItem884.ForceApplyResources = ""
        ValueListItem885.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem885, "ValueListItem885")
        ValueListItem885.ForceApplyResources = ""
        ValueListItem886.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem886, "ValueListItem886")
        ValueListItem886.ForceApplyResources = ""
        ValueListItem887.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem887, "ValueListItem887")
        ValueListItem887.ForceApplyResources = ""
        ValueListItem888.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem888, "ValueListItem888")
        ValueListItem888.ForceApplyResources = ""
        ValueListItem889.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem889, "ValueListItem889")
        ValueListItem889.ForceApplyResources = ""
        ValueListItem890.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem890, "ValueListItem890")
        ValueListItem890.ForceApplyResources = ""
        ValueListItem891.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem891, "ValueListItem891")
        ValueListItem891.ForceApplyResources = ""
        ValueListItem892.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem892, "ValueListItem892")
        ValueListItem892.ForceApplyResources = ""
        ValueListItem893.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem893, "ValueListItem893")
        ValueListItem893.ForceApplyResources = ""
        ValueListItem894.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem894, "ValueListItem894")
        ValueListItem894.ForceApplyResources = ""
        ValueListItem895.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem895, "ValueListItem895")
        ValueListItem895.ForceApplyResources = ""
        ValueListItem896.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem896, "ValueListItem896")
        ValueListItem896.ForceApplyResources = ""
        ValueListItem897.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem897, "ValueListItem897")
        ValueListItem897.ForceApplyResources = ""
        ValueListItem898.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem898, "ValueListItem898")
        ValueListItem898.ForceApplyResources = ""
        ValueListItem899.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem899, "ValueListItem899")
        ValueListItem899.ForceApplyResources = ""
        ValueListItem900.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem900, "ValueListItem900")
        ValueListItem900.ForceApplyResources = ""
        ValueListItem901.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem901, "ValueListItem901")
        ValueListItem901.ForceApplyResources = ""
        ValueListItem902.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem902, "ValueListItem902")
        ValueListItem902.ForceApplyResources = ""
        ValueListItem903.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem903, "ValueListItem903")
        ValueListItem903.ForceApplyResources = ""
        ValueListItem904.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem904, "ValueListItem904")
        ValueListItem904.ForceApplyResources = ""
        ValueListItem905.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem905, "ValueListItem905")
        ValueListItem905.ForceApplyResources = ""
        ValueListItem906.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem906, "ValueListItem906")
        ValueListItem906.ForceApplyResources = ""
        ValueListItem907.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem907, "ValueListItem907")
        ValueListItem907.ForceApplyResources = ""
        ValueListItem908.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem908, "ValueListItem908")
        ValueListItem908.ForceApplyResources = ""
        ValueListItem909.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem909, "ValueListItem909")
        ValueListItem909.ForceApplyResources = ""
        ValueListItem910.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem910, "ValueListItem910")
        ValueListItem910.ForceApplyResources = ""
        ValueListItem911.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem911, "ValueListItem911")
        ValueListItem911.ForceApplyResources = ""
        ValueListItem912.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem912, "ValueListItem912")
        ValueListItem912.ForceApplyResources = ""
        ValueListItem817.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem817, "ValueListItem817")
        ValueListItem817.ForceApplyResources = ""
        ValueListItem818.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem818, "ValueListItem818")
        ValueListItem818.ForceApplyResources = ""
        ValueListItem819.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem819, "ValueListItem819")
        ValueListItem819.ForceApplyResources = ""
        ValueListItem820.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem820, "ValueListItem820")
        ValueListItem820.ForceApplyResources = ""
        ValueListItem821.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem821, "ValueListItem821")
        ValueListItem821.ForceApplyResources = ""
        ValueListItem822.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem822, "ValueListItem822")
        ValueListItem822.ForceApplyResources = ""
        ValueListItem823.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem823, "ValueListItem823")
        ValueListItem823.ForceApplyResources = ""
        ValueListItem824.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem824, "ValueListItem824")
        ValueListItem824.ForceApplyResources = ""
        ValueListItem825.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem825, "ValueListItem825")
        ValueListItem825.ForceApplyResources = ""
        ValueListItem826.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem826, "ValueListItem826")
        ValueListItem826.ForceApplyResources = ""
        ValueListItem827.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem827, "ValueListItem827")
        ValueListItem827.ForceApplyResources = ""
        ValueListItem828.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem828, "ValueListItem828")
        ValueListItem828.ForceApplyResources = ""
        ValueListItem829.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem829, "ValueListItem829")
        ValueListItem829.ForceApplyResources = ""
        ValueListItem830.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem830, "ValueListItem830")
        ValueListItem830.ForceApplyResources = ""
        ValueListItem831.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem831, "ValueListItem831")
        ValueListItem831.ForceApplyResources = ""
        ValueListItem832.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem832, "ValueListItem832")
        ValueListItem832.ForceApplyResources = ""
        ValueListItem833.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem833, "ValueListItem833")
        ValueListItem833.ForceApplyResources = ""
        ValueListItem834.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem834, "ValueListItem834")
        ValueListItem834.ForceApplyResources = ""
        ValueListItem835.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem835, "ValueListItem835")
        ValueListItem835.ForceApplyResources = ""
        ValueListItem836.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem836, "ValueListItem836")
        ValueListItem836.ForceApplyResources = ""
        ValueListItem837.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem837, "ValueListItem837")
        ValueListItem837.ForceApplyResources = ""
        ValueListItem838.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem838, "ValueListItem838")
        ValueListItem838.ForceApplyResources = ""
        ValueListItem839.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem839, "ValueListItem839")
        ValueListItem839.ForceApplyResources = ""
        ValueListItem840.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem840, "ValueListItem840")
        ValueListItem840.ForceApplyResources = ""
        ValueListItem841.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem841, "ValueListItem841")
        ValueListItem841.ForceApplyResources = ""
        ValueListItem842.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem842, "ValueListItem842")
        ValueListItem842.ForceApplyResources = ""
        ValueListItem843.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem843, "ValueListItem843")
        ValueListItem843.ForceApplyResources = ""
        ValueListItem844.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem844, "ValueListItem844")
        ValueListItem844.ForceApplyResources = ""
        ValueListItem845.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem845, "ValueListItem845")
        ValueListItem845.ForceApplyResources = ""
        ValueListItem846.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem846, "ValueListItem846")
        ValueListItem846.ForceApplyResources = ""
        ValueListItem847.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem847, "ValueListItem847")
        ValueListItem847.ForceApplyResources = ""
        ValueListItem848.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem848, "ValueListItem848")
        ValueListItem848.ForceApplyResources = ""
        ValueListItem849.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem849, "ValueListItem849")
        ValueListItem849.ForceApplyResources = ""
        ValueListItem850.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem850, "ValueListItem850")
        ValueListItem850.ForceApplyResources = ""
        ValueListItem851.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem851, "ValueListItem851")
        ValueListItem851.ForceApplyResources = ""
        ValueListItem852.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem852, "ValueListItem852")
        ValueListItem852.ForceApplyResources = ""
        ValueListItem853.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem853, "ValueListItem853")
        ValueListItem853.ForceApplyResources = ""
        ValueListItem854.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem854, "ValueListItem854")
        ValueListItem854.ForceApplyResources = ""
        ValueListItem855.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem855, "ValueListItem855")
        ValueListItem855.ForceApplyResources = ""
        ValueListItem856.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem856, "ValueListItem856")
        ValueListItem856.ForceApplyResources = ""
        ValueListItem857.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem857, "ValueListItem857")
        ValueListItem857.ForceApplyResources = ""
        ValueListItem858.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem858, "ValueListItem858")
        ValueListItem858.ForceApplyResources = ""
        ValueListItem859.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem859, "ValueListItem859")
        ValueListItem859.ForceApplyResources = ""
        ValueListItem860.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem860, "ValueListItem860")
        ValueListItem860.ForceApplyResources = ""
        ValueListItem861.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem861, "ValueListItem861")
        ValueListItem861.ForceApplyResources = ""
        ValueListItem862.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem862, "ValueListItem862")
        ValueListItem862.ForceApplyResources = ""
        ValueListItem863.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem863, "ValueListItem863")
        ValueListItem863.ForceApplyResources = ""
        ValueListItem864.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem864, "ValueListItem864")
        ValueListItem864.ForceApplyResources = ""
        ValueListItem769.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem769, "ValueListItem769")
        ValueListItem769.ForceApplyResources = ""
        ValueListItem770.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem770, "ValueListItem770")
        ValueListItem770.ForceApplyResources = ""
        ValueListItem771.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem771, "ValueListItem771")
        ValueListItem771.ForceApplyResources = ""
        ValueListItem772.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem772, "ValueListItem772")
        ValueListItem772.ForceApplyResources = ""
        ValueListItem773.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem773, "ValueListItem773")
        ValueListItem773.ForceApplyResources = ""
        ValueListItem774.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem774, "ValueListItem774")
        ValueListItem774.ForceApplyResources = ""
        ValueListItem775.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem775, "ValueListItem775")
        ValueListItem775.ForceApplyResources = ""
        ValueListItem776.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem776, "ValueListItem776")
        ValueListItem776.ForceApplyResources = ""
        ValueListItem777.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem777, "ValueListItem777")
        ValueListItem777.ForceApplyResources = ""
        ValueListItem778.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem778, "ValueListItem778")
        ValueListItem778.ForceApplyResources = ""
        ValueListItem779.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem779, "ValueListItem779")
        ValueListItem779.ForceApplyResources = ""
        ValueListItem780.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem780, "ValueListItem780")
        ValueListItem780.ForceApplyResources = ""
        ValueListItem781.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem781, "ValueListItem781")
        ValueListItem781.ForceApplyResources = ""
        ValueListItem782.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem782, "ValueListItem782")
        ValueListItem782.ForceApplyResources = ""
        ValueListItem783.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem783, "ValueListItem783")
        ValueListItem783.ForceApplyResources = ""
        ValueListItem784.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem784, "ValueListItem784")
        ValueListItem784.ForceApplyResources = ""
        ValueListItem785.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem785, "ValueListItem785")
        ValueListItem785.ForceApplyResources = ""
        ValueListItem786.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem786, "ValueListItem786")
        ValueListItem786.ForceApplyResources = ""
        ValueListItem787.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem787, "ValueListItem787")
        ValueListItem787.ForceApplyResources = ""
        ValueListItem788.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem788, "ValueListItem788")
        ValueListItem788.ForceApplyResources = ""
        ValueListItem789.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem789, "ValueListItem789")
        ValueListItem789.ForceApplyResources = ""
        ValueListItem790.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem790, "ValueListItem790")
        ValueListItem790.ForceApplyResources = ""
        ValueListItem791.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem791, "ValueListItem791")
        ValueListItem791.ForceApplyResources = ""
        ValueListItem792.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem792, "ValueListItem792")
        ValueListItem792.ForceApplyResources = ""
        ValueListItem793.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem793, "ValueListItem793")
        ValueListItem793.ForceApplyResources = ""
        ValueListItem794.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem794, "ValueListItem794")
        ValueListItem794.ForceApplyResources = ""
        ValueListItem795.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem795, "ValueListItem795")
        ValueListItem795.ForceApplyResources = ""
        ValueListItem796.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem796, "ValueListItem796")
        ValueListItem796.ForceApplyResources = ""
        ValueListItem797.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem797, "ValueListItem797")
        ValueListItem797.ForceApplyResources = ""
        ValueListItem798.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem798, "ValueListItem798")
        ValueListItem798.ForceApplyResources = ""
        ValueListItem799.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem799, "ValueListItem799")
        ValueListItem799.ForceApplyResources = ""
        ValueListItem800.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem800, "ValueListItem800")
        ValueListItem800.ForceApplyResources = ""
        ValueListItem801.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem801, "ValueListItem801")
        ValueListItem801.ForceApplyResources = ""
        ValueListItem802.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem802, "ValueListItem802")
        ValueListItem802.ForceApplyResources = ""
        ValueListItem803.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem803, "ValueListItem803")
        ValueListItem803.ForceApplyResources = ""
        ValueListItem804.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem804, "ValueListItem804")
        ValueListItem804.ForceApplyResources = ""
        ValueListItem805.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem805, "ValueListItem805")
        ValueListItem805.ForceApplyResources = ""
        ValueListItem806.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem806, "ValueListItem806")
        ValueListItem806.ForceApplyResources = ""
        ValueListItem807.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem807, "ValueListItem807")
        ValueListItem807.ForceApplyResources = ""
        ValueListItem808.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem808, "ValueListItem808")
        ValueListItem808.ForceApplyResources = ""
        ValueListItem809.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem809, "ValueListItem809")
        ValueListItem809.ForceApplyResources = ""
        ValueListItem810.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem810, "ValueListItem810")
        ValueListItem810.ForceApplyResources = ""
        ValueListItem811.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem811, "ValueListItem811")
        ValueListItem811.ForceApplyResources = ""
        ValueListItem812.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem812, "ValueListItem812")
        ValueListItem812.ForceApplyResources = ""
        ValueListItem813.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem813, "ValueListItem813")
        ValueListItem813.ForceApplyResources = ""
        ValueListItem814.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem814, "ValueListItem814")
        ValueListItem814.ForceApplyResources = ""
        ValueListItem815.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem815, "ValueListItem815")
        ValueListItem815.ForceApplyResources = ""
        ValueListItem816.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem816, "ValueListItem816")
        ValueListItem816.ForceApplyResources = ""
        ValueListItem721.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem721, "ValueListItem721")
        ValueListItem721.ForceApplyResources = ""
        ValueListItem722.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem722, "ValueListItem722")
        ValueListItem722.ForceApplyResources = ""
        ValueListItem723.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem723, "ValueListItem723")
        ValueListItem723.ForceApplyResources = ""
        ValueListItem724.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem724, "ValueListItem724")
        ValueListItem724.ForceApplyResources = ""
        ValueListItem725.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem725, "ValueListItem725")
        ValueListItem725.ForceApplyResources = ""
        ValueListItem726.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem726, "ValueListItem726")
        ValueListItem726.ForceApplyResources = ""
        ValueListItem727.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem727, "ValueListItem727")
        ValueListItem727.ForceApplyResources = ""
        ValueListItem728.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem728, "ValueListItem728")
        ValueListItem728.ForceApplyResources = ""
        ValueListItem729.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem729, "ValueListItem729")
        ValueListItem729.ForceApplyResources = ""
        ValueListItem730.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem730, "ValueListItem730")
        ValueListItem730.ForceApplyResources = ""
        ValueListItem731.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem731, "ValueListItem731")
        ValueListItem731.ForceApplyResources = ""
        ValueListItem732.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem732, "ValueListItem732")
        ValueListItem732.ForceApplyResources = ""
        ValueListItem733.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem733, "ValueListItem733")
        ValueListItem733.ForceApplyResources = ""
        ValueListItem734.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem734, "ValueListItem734")
        ValueListItem734.ForceApplyResources = ""
        ValueListItem735.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem735, "ValueListItem735")
        ValueListItem735.ForceApplyResources = ""
        ValueListItem736.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem736, "ValueListItem736")
        ValueListItem736.ForceApplyResources = ""
        ValueListItem737.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem737, "ValueListItem737")
        ValueListItem737.ForceApplyResources = ""
        ValueListItem738.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem738, "ValueListItem738")
        ValueListItem738.ForceApplyResources = ""
        ValueListItem739.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem739, "ValueListItem739")
        ValueListItem739.ForceApplyResources = ""
        ValueListItem740.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem740, "ValueListItem740")
        ValueListItem740.ForceApplyResources = ""
        ValueListItem741.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem741, "ValueListItem741")
        ValueListItem741.ForceApplyResources = ""
        ValueListItem742.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem742, "ValueListItem742")
        ValueListItem742.ForceApplyResources = ""
        ValueListItem743.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem743, "ValueListItem743")
        ValueListItem743.ForceApplyResources = ""
        ValueListItem744.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem744, "ValueListItem744")
        ValueListItem744.ForceApplyResources = ""
        ValueListItem745.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem745, "ValueListItem745")
        ValueListItem745.ForceApplyResources = ""
        ValueListItem746.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem746, "ValueListItem746")
        ValueListItem746.ForceApplyResources = ""
        ValueListItem747.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem747, "ValueListItem747")
        ValueListItem747.ForceApplyResources = ""
        ValueListItem748.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem748, "ValueListItem748")
        ValueListItem748.ForceApplyResources = ""
        ValueListItem749.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem749, "ValueListItem749")
        ValueListItem749.ForceApplyResources = ""
        ValueListItem750.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem750, "ValueListItem750")
        ValueListItem750.ForceApplyResources = ""
        ValueListItem751.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem751, "ValueListItem751")
        ValueListItem751.ForceApplyResources = ""
        ValueListItem752.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem752, "ValueListItem752")
        ValueListItem752.ForceApplyResources = ""
        ValueListItem753.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem753, "ValueListItem753")
        ValueListItem753.ForceApplyResources = ""
        ValueListItem754.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem754, "ValueListItem754")
        ValueListItem754.ForceApplyResources = ""
        ValueListItem755.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem755, "ValueListItem755")
        ValueListItem755.ForceApplyResources = ""
        ValueListItem756.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem756, "ValueListItem756")
        ValueListItem756.ForceApplyResources = ""
        ValueListItem757.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem757, "ValueListItem757")
        ValueListItem757.ForceApplyResources = ""
        ValueListItem758.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem758, "ValueListItem758")
        ValueListItem758.ForceApplyResources = ""
        ValueListItem759.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem759, "ValueListItem759")
        ValueListItem759.ForceApplyResources = ""
        ValueListItem760.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem760, "ValueListItem760")
        ValueListItem760.ForceApplyResources = ""
        ValueListItem761.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem761, "ValueListItem761")
        ValueListItem761.ForceApplyResources = ""
        ValueListItem762.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem762, "ValueListItem762")
        ValueListItem762.ForceApplyResources = ""
        ValueListItem763.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem763, "ValueListItem763")
        ValueListItem763.ForceApplyResources = ""
        ValueListItem764.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem764, "ValueListItem764")
        ValueListItem764.ForceApplyResources = ""
        ValueListItem765.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem765, "ValueListItem765")
        ValueListItem765.ForceApplyResources = ""
        ValueListItem766.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem766, "ValueListItem766")
        ValueListItem766.ForceApplyResources = ""
        ValueListItem767.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem767, "ValueListItem767")
        ValueListItem767.ForceApplyResources = ""
        ValueListItem768.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem768, "ValueListItem768")
        ValueListItem768.ForceApplyResources = ""
        ValueListItem673.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem673, "ValueListItem673")
        ValueListItem673.ForceApplyResources = ""
        ValueListItem674.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem674, "ValueListItem674")
        ValueListItem674.ForceApplyResources = ""
        ValueListItem675.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem675, "ValueListItem675")
        ValueListItem675.ForceApplyResources = ""
        ValueListItem676.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem676, "ValueListItem676")
        ValueListItem676.ForceApplyResources = ""
        ValueListItem677.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem677, "ValueListItem677")
        ValueListItem677.ForceApplyResources = ""
        ValueListItem678.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem678, "ValueListItem678")
        ValueListItem678.ForceApplyResources = ""
        ValueListItem679.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem679, "ValueListItem679")
        ValueListItem679.ForceApplyResources = ""
        ValueListItem680.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem680, "ValueListItem680")
        ValueListItem680.ForceApplyResources = ""
        ValueListItem681.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem681, "ValueListItem681")
        ValueListItem681.ForceApplyResources = ""
        ValueListItem682.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem682, "ValueListItem682")
        ValueListItem682.ForceApplyResources = ""
        ValueListItem683.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem683, "ValueListItem683")
        ValueListItem683.ForceApplyResources = ""
        ValueListItem684.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem684, "ValueListItem684")
        ValueListItem684.ForceApplyResources = ""
        ValueListItem685.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem685, "ValueListItem685")
        ValueListItem685.ForceApplyResources = ""
        ValueListItem686.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem686, "ValueListItem686")
        ValueListItem686.ForceApplyResources = ""
        ValueListItem687.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem687, "ValueListItem687")
        ValueListItem687.ForceApplyResources = ""
        ValueListItem688.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem688, "ValueListItem688")
        ValueListItem688.ForceApplyResources = ""
        ValueListItem689.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem689, "ValueListItem689")
        ValueListItem689.ForceApplyResources = ""
        ValueListItem690.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem690, "ValueListItem690")
        ValueListItem690.ForceApplyResources = ""
        ValueListItem691.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem691, "ValueListItem691")
        ValueListItem691.ForceApplyResources = ""
        ValueListItem692.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem692, "ValueListItem692")
        ValueListItem692.ForceApplyResources = ""
        ValueListItem693.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem693, "ValueListItem693")
        ValueListItem693.ForceApplyResources = ""
        ValueListItem694.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem694, "ValueListItem694")
        ValueListItem694.ForceApplyResources = ""
        ValueListItem695.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem695, "ValueListItem695")
        ValueListItem695.ForceApplyResources = ""
        ValueListItem696.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem696, "ValueListItem696")
        ValueListItem696.ForceApplyResources = ""
        ValueListItem697.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem697, "ValueListItem697")
        ValueListItem697.ForceApplyResources = ""
        ValueListItem698.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem698, "ValueListItem698")
        ValueListItem698.ForceApplyResources = ""
        ValueListItem699.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem699, "ValueListItem699")
        ValueListItem699.ForceApplyResources = ""
        ValueListItem700.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem700, "ValueListItem700")
        ValueListItem700.ForceApplyResources = ""
        ValueListItem701.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem701, "ValueListItem701")
        ValueListItem701.ForceApplyResources = ""
        ValueListItem702.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem702, "ValueListItem702")
        ValueListItem702.ForceApplyResources = ""
        ValueListItem703.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem703, "ValueListItem703")
        ValueListItem703.ForceApplyResources = ""
        ValueListItem704.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem704, "ValueListItem704")
        ValueListItem704.ForceApplyResources = ""
        ValueListItem705.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem705, "ValueListItem705")
        ValueListItem705.ForceApplyResources = ""
        ValueListItem706.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem706, "ValueListItem706")
        ValueListItem706.ForceApplyResources = ""
        ValueListItem707.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem707, "ValueListItem707")
        ValueListItem707.ForceApplyResources = ""
        ValueListItem708.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem708, "ValueListItem708")
        ValueListItem708.ForceApplyResources = ""
        ValueListItem709.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem709, "ValueListItem709")
        ValueListItem709.ForceApplyResources = ""
        ValueListItem710.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem710, "ValueListItem710")
        ValueListItem710.ForceApplyResources = ""
        ValueListItem711.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem711, "ValueListItem711")
        ValueListItem711.ForceApplyResources = ""
        ValueListItem712.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem712, "ValueListItem712")
        ValueListItem712.ForceApplyResources = ""
        ValueListItem713.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem713, "ValueListItem713")
        ValueListItem713.ForceApplyResources = ""
        ValueListItem714.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem714, "ValueListItem714")
        ValueListItem714.ForceApplyResources = ""
        ValueListItem715.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem715, "ValueListItem715")
        ValueListItem715.ForceApplyResources = ""
        ValueListItem716.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem716, "ValueListItem716")
        ValueListItem716.ForceApplyResources = ""
        ValueListItem717.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem717, "ValueListItem717")
        ValueListItem717.ForceApplyResources = ""
        ValueListItem718.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem718, "ValueListItem718")
        ValueListItem718.ForceApplyResources = ""
        ValueListItem719.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem719, "ValueListItem719")
        ValueListItem719.ForceApplyResources = ""
        ValueListItem720.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem720, "ValueListItem720")
        ValueListItem720.ForceApplyResources = ""
        ValueListItem625.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem625, "ValueListItem625")
        ValueListItem625.ForceApplyResources = ""
        ValueListItem626.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem626, "ValueListItem626")
        ValueListItem626.ForceApplyResources = ""
        ValueListItem627.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem627, "ValueListItem627")
        ValueListItem627.ForceApplyResources = ""
        ValueListItem628.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem628, "ValueListItem628")
        ValueListItem628.ForceApplyResources = ""
        ValueListItem629.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem629, "ValueListItem629")
        ValueListItem629.ForceApplyResources = ""
        ValueListItem630.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem630, "ValueListItem630")
        ValueListItem630.ForceApplyResources = ""
        ValueListItem631.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem631, "ValueListItem631")
        ValueListItem631.ForceApplyResources = ""
        ValueListItem632.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem632, "ValueListItem632")
        ValueListItem632.ForceApplyResources = ""
        ValueListItem633.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem633, "ValueListItem633")
        ValueListItem633.ForceApplyResources = ""
        ValueListItem634.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem634, "ValueListItem634")
        ValueListItem634.ForceApplyResources = ""
        ValueListItem635.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem635, "ValueListItem635")
        ValueListItem635.ForceApplyResources = ""
        ValueListItem636.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem636, "ValueListItem636")
        ValueListItem636.ForceApplyResources = ""
        ValueListItem637.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem637, "ValueListItem637")
        ValueListItem637.ForceApplyResources = ""
        ValueListItem638.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem638, "ValueListItem638")
        ValueListItem638.ForceApplyResources = ""
        ValueListItem639.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem639, "ValueListItem639")
        ValueListItem639.ForceApplyResources = ""
        ValueListItem640.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem640, "ValueListItem640")
        ValueListItem640.ForceApplyResources = ""
        ValueListItem641.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem641, "ValueListItem641")
        ValueListItem641.ForceApplyResources = ""
        ValueListItem642.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem642, "ValueListItem642")
        ValueListItem642.ForceApplyResources = ""
        ValueListItem643.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem643, "ValueListItem643")
        ValueListItem643.ForceApplyResources = ""
        ValueListItem644.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem644, "ValueListItem644")
        ValueListItem644.ForceApplyResources = ""
        ValueListItem645.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem645, "ValueListItem645")
        ValueListItem645.ForceApplyResources = ""
        ValueListItem646.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem646, "ValueListItem646")
        ValueListItem646.ForceApplyResources = ""
        ValueListItem647.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem647, "ValueListItem647")
        ValueListItem647.ForceApplyResources = ""
        ValueListItem648.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem648, "ValueListItem648")
        ValueListItem648.ForceApplyResources = ""
        ValueListItem649.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem649, "ValueListItem649")
        ValueListItem649.ForceApplyResources = ""
        ValueListItem650.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem650, "ValueListItem650")
        ValueListItem650.ForceApplyResources = ""
        ValueListItem651.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem651, "ValueListItem651")
        ValueListItem651.ForceApplyResources = ""
        ValueListItem652.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem652, "ValueListItem652")
        ValueListItem652.ForceApplyResources = ""
        ValueListItem653.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem653, "ValueListItem653")
        ValueListItem653.ForceApplyResources = ""
        ValueListItem654.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem654, "ValueListItem654")
        ValueListItem654.ForceApplyResources = ""
        ValueListItem655.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem655, "ValueListItem655")
        ValueListItem655.ForceApplyResources = ""
        ValueListItem656.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem656, "ValueListItem656")
        ValueListItem656.ForceApplyResources = ""
        ValueListItem657.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem657, "ValueListItem657")
        ValueListItem657.ForceApplyResources = ""
        ValueListItem658.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem658, "ValueListItem658")
        ValueListItem658.ForceApplyResources = ""
        ValueListItem659.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem659, "ValueListItem659")
        ValueListItem659.ForceApplyResources = ""
        ValueListItem660.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem660, "ValueListItem660")
        ValueListItem660.ForceApplyResources = ""
        ValueListItem661.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem661, "ValueListItem661")
        ValueListItem661.ForceApplyResources = ""
        ValueListItem662.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem662, "ValueListItem662")
        ValueListItem662.ForceApplyResources = ""
        ValueListItem663.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem663, "ValueListItem663")
        ValueListItem663.ForceApplyResources = ""
        ValueListItem664.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem664, "ValueListItem664")
        ValueListItem664.ForceApplyResources = ""
        ValueListItem665.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem665, "ValueListItem665")
        ValueListItem665.ForceApplyResources = ""
        ValueListItem666.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem666, "ValueListItem666")
        ValueListItem666.ForceApplyResources = ""
        ValueListItem667.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem667, "ValueListItem667")
        ValueListItem667.ForceApplyResources = ""
        ValueListItem668.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem668, "ValueListItem668")
        ValueListItem668.ForceApplyResources = ""
        ValueListItem669.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem669, "ValueListItem669")
        ValueListItem669.ForceApplyResources = ""
        ValueListItem670.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem670, "ValueListItem670")
        ValueListItem670.ForceApplyResources = ""
        ValueListItem671.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem671, "ValueListItem671")
        ValueListItem671.ForceApplyResources = ""
        ValueListItem672.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem672, "ValueListItem672")
        ValueListItem672.ForceApplyResources = ""
        ValueListItem577.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem577, "ValueListItem577")
        ValueListItem577.ForceApplyResources = ""
        ValueListItem578.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem578, "ValueListItem578")
        ValueListItem578.ForceApplyResources = ""
        ValueListItem579.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem579, "ValueListItem579")
        ValueListItem579.ForceApplyResources = ""
        ValueListItem580.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem580, "ValueListItem580")
        ValueListItem580.ForceApplyResources = ""
        ValueListItem581.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem581, "ValueListItem581")
        ValueListItem581.ForceApplyResources = ""
        ValueListItem582.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem582, "ValueListItem582")
        ValueListItem582.ForceApplyResources = ""
        ValueListItem583.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem583, "ValueListItem583")
        ValueListItem583.ForceApplyResources = ""
        ValueListItem584.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem584, "ValueListItem584")
        ValueListItem584.ForceApplyResources = ""
        ValueListItem585.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem585, "ValueListItem585")
        ValueListItem585.ForceApplyResources = ""
        ValueListItem586.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem586, "ValueListItem586")
        ValueListItem586.ForceApplyResources = ""
        ValueListItem587.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem587, "ValueListItem587")
        ValueListItem587.ForceApplyResources = ""
        ValueListItem588.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem588, "ValueListItem588")
        ValueListItem588.ForceApplyResources = ""
        ValueListItem589.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem589, "ValueListItem589")
        ValueListItem589.ForceApplyResources = ""
        ValueListItem590.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem590, "ValueListItem590")
        ValueListItem590.ForceApplyResources = ""
        ValueListItem591.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem591, "ValueListItem591")
        ValueListItem591.ForceApplyResources = ""
        ValueListItem592.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem592, "ValueListItem592")
        ValueListItem592.ForceApplyResources = ""
        ValueListItem593.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem593, "ValueListItem593")
        ValueListItem593.ForceApplyResources = ""
        ValueListItem594.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem594, "ValueListItem594")
        ValueListItem594.ForceApplyResources = ""
        ValueListItem595.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem595, "ValueListItem595")
        ValueListItem595.ForceApplyResources = ""
        ValueListItem596.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem596, "ValueListItem596")
        ValueListItem596.ForceApplyResources = ""
        ValueListItem597.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem597, "ValueListItem597")
        ValueListItem597.ForceApplyResources = ""
        ValueListItem598.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem598, "ValueListItem598")
        ValueListItem598.ForceApplyResources = ""
        ValueListItem599.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem599, "ValueListItem599")
        ValueListItem599.ForceApplyResources = ""
        ValueListItem600.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem600, "ValueListItem600")
        ValueListItem600.ForceApplyResources = ""
        ValueListItem601.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem601, "ValueListItem601")
        ValueListItem601.ForceApplyResources = ""
        ValueListItem602.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem602, "ValueListItem602")
        ValueListItem602.ForceApplyResources = ""
        ValueListItem603.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem603, "ValueListItem603")
        ValueListItem603.ForceApplyResources = ""
        ValueListItem604.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem604, "ValueListItem604")
        ValueListItem604.ForceApplyResources = ""
        ValueListItem605.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem605, "ValueListItem605")
        ValueListItem605.ForceApplyResources = ""
        ValueListItem606.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem606, "ValueListItem606")
        ValueListItem606.ForceApplyResources = ""
        ValueListItem607.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem607, "ValueListItem607")
        ValueListItem607.ForceApplyResources = ""
        ValueListItem608.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem608, "ValueListItem608")
        ValueListItem608.ForceApplyResources = ""
        ValueListItem609.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem609, "ValueListItem609")
        ValueListItem609.ForceApplyResources = ""
        ValueListItem610.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem610, "ValueListItem610")
        ValueListItem610.ForceApplyResources = ""
        ValueListItem611.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem611, "ValueListItem611")
        ValueListItem611.ForceApplyResources = ""
        ValueListItem612.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem612, "ValueListItem612")
        ValueListItem612.ForceApplyResources = ""
        ValueListItem613.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem613, "ValueListItem613")
        ValueListItem613.ForceApplyResources = ""
        ValueListItem614.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem614, "ValueListItem614")
        ValueListItem614.ForceApplyResources = ""
        ValueListItem615.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem615, "ValueListItem615")
        ValueListItem615.ForceApplyResources = ""
        ValueListItem616.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem616, "ValueListItem616")
        ValueListItem616.ForceApplyResources = ""
        ValueListItem617.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem617, "ValueListItem617")
        ValueListItem617.ForceApplyResources = ""
        ValueListItem618.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem618, "ValueListItem618")
        ValueListItem618.ForceApplyResources = ""
        ValueListItem619.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem619, "ValueListItem619")
        ValueListItem619.ForceApplyResources = ""
        ValueListItem620.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem620, "ValueListItem620")
        ValueListItem620.ForceApplyResources = ""
        ValueListItem621.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem621, "ValueListItem621")
        ValueListItem621.ForceApplyResources = ""
        ValueListItem622.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem622, "ValueListItem622")
        ValueListItem622.ForceApplyResources = ""
        ValueListItem623.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem623, "ValueListItem623")
        ValueListItem623.ForceApplyResources = ""
        ValueListItem624.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem624, "ValueListItem624")
        ValueListItem624.ForceApplyResources = ""
        ValueListItem529.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem529, "ValueListItem529")
        ValueListItem529.ForceApplyResources = ""
        ValueListItem530.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem530, "ValueListItem530")
        ValueListItem530.ForceApplyResources = ""
        ValueListItem531.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem531, "ValueListItem531")
        ValueListItem531.ForceApplyResources = ""
        ValueListItem532.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem532, "ValueListItem532")
        ValueListItem532.ForceApplyResources = ""
        ValueListItem533.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem533, "ValueListItem533")
        ValueListItem533.ForceApplyResources = ""
        ValueListItem534.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem534, "ValueListItem534")
        ValueListItem534.ForceApplyResources = ""
        ValueListItem535.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem535, "ValueListItem535")
        ValueListItem535.ForceApplyResources = ""
        ValueListItem536.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem536, "ValueListItem536")
        ValueListItem536.ForceApplyResources = ""
        ValueListItem537.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem537, "ValueListItem537")
        ValueListItem537.ForceApplyResources = ""
        ValueListItem538.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem538, "ValueListItem538")
        ValueListItem538.ForceApplyResources = ""
        ValueListItem539.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem539, "ValueListItem539")
        ValueListItem539.ForceApplyResources = ""
        ValueListItem540.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem540, "ValueListItem540")
        ValueListItem540.ForceApplyResources = ""
        ValueListItem541.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem541, "ValueListItem541")
        ValueListItem541.ForceApplyResources = ""
        ValueListItem542.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem542, "ValueListItem542")
        ValueListItem542.ForceApplyResources = ""
        ValueListItem543.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem543, "ValueListItem543")
        ValueListItem543.ForceApplyResources = ""
        ValueListItem544.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem544, "ValueListItem544")
        ValueListItem544.ForceApplyResources = ""
        ValueListItem545.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem545, "ValueListItem545")
        ValueListItem545.ForceApplyResources = ""
        ValueListItem546.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem546, "ValueListItem546")
        ValueListItem546.ForceApplyResources = ""
        ValueListItem547.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem547, "ValueListItem547")
        ValueListItem547.ForceApplyResources = ""
        ValueListItem548.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem548, "ValueListItem548")
        ValueListItem548.ForceApplyResources = ""
        ValueListItem549.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem549, "ValueListItem549")
        ValueListItem549.ForceApplyResources = ""
        ValueListItem550.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem550, "ValueListItem550")
        ValueListItem550.ForceApplyResources = ""
        ValueListItem551.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem551, "ValueListItem551")
        ValueListItem551.ForceApplyResources = ""
        ValueListItem552.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem552, "ValueListItem552")
        ValueListItem552.ForceApplyResources = ""
        ValueListItem553.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem553, "ValueListItem553")
        ValueListItem553.ForceApplyResources = ""
        ValueListItem554.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem554, "ValueListItem554")
        ValueListItem554.ForceApplyResources = ""
        ValueListItem555.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem555, "ValueListItem555")
        ValueListItem555.ForceApplyResources = ""
        ValueListItem556.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem556, "ValueListItem556")
        ValueListItem556.ForceApplyResources = ""
        ValueListItem557.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem557, "ValueListItem557")
        ValueListItem557.ForceApplyResources = ""
        ValueListItem558.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem558, "ValueListItem558")
        ValueListItem558.ForceApplyResources = ""
        ValueListItem559.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem559, "ValueListItem559")
        ValueListItem559.ForceApplyResources = ""
        ValueListItem560.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem560, "ValueListItem560")
        ValueListItem560.ForceApplyResources = ""
        ValueListItem561.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem561, "ValueListItem561")
        ValueListItem561.ForceApplyResources = ""
        ValueListItem562.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem562, "ValueListItem562")
        ValueListItem562.ForceApplyResources = ""
        ValueListItem563.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem563, "ValueListItem563")
        ValueListItem563.ForceApplyResources = ""
        ValueListItem564.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem564, "ValueListItem564")
        ValueListItem564.ForceApplyResources = ""
        ValueListItem565.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem565, "ValueListItem565")
        ValueListItem565.ForceApplyResources = ""
        ValueListItem566.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem566, "ValueListItem566")
        ValueListItem566.ForceApplyResources = ""
        ValueListItem567.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem567, "ValueListItem567")
        ValueListItem567.ForceApplyResources = ""
        ValueListItem568.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem568, "ValueListItem568")
        ValueListItem568.ForceApplyResources = ""
        ValueListItem569.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem569, "ValueListItem569")
        ValueListItem569.ForceApplyResources = ""
        ValueListItem570.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem570, "ValueListItem570")
        ValueListItem570.ForceApplyResources = ""
        ValueListItem571.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem571, "ValueListItem571")
        ValueListItem571.ForceApplyResources = ""
        ValueListItem572.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem572, "ValueListItem572")
        ValueListItem572.ForceApplyResources = ""
        ValueListItem573.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem573, "ValueListItem573")
        ValueListItem573.ForceApplyResources = ""
        ValueListItem574.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem574, "ValueListItem574")
        ValueListItem574.ForceApplyResources = ""
        ValueListItem575.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem575, "ValueListItem575")
        ValueListItem575.ForceApplyResources = ""
        ValueListItem576.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem576, "ValueListItem576")
        ValueListItem576.ForceApplyResources = ""
        ValueListItem481.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem481, "ValueListItem481")
        ValueListItem481.ForceApplyResources = ""
        ValueListItem482.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem482, "ValueListItem482")
        ValueListItem482.ForceApplyResources = ""
        ValueListItem483.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem483, "ValueListItem483")
        ValueListItem483.ForceApplyResources = ""
        ValueListItem484.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem484, "ValueListItem484")
        ValueListItem484.ForceApplyResources = ""
        ValueListItem485.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem485, "ValueListItem485")
        ValueListItem485.ForceApplyResources = ""
        ValueListItem486.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem486, "ValueListItem486")
        ValueListItem486.ForceApplyResources = ""
        ValueListItem487.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem487, "ValueListItem487")
        ValueListItem487.ForceApplyResources = ""
        ValueListItem488.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem488, "ValueListItem488")
        ValueListItem488.ForceApplyResources = ""
        ValueListItem489.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem489, "ValueListItem489")
        ValueListItem489.ForceApplyResources = ""
        ValueListItem490.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem490, "ValueListItem490")
        ValueListItem490.ForceApplyResources = ""
        ValueListItem491.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem491, "ValueListItem491")
        ValueListItem491.ForceApplyResources = ""
        ValueListItem492.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem492, "ValueListItem492")
        ValueListItem492.ForceApplyResources = ""
        ValueListItem493.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem493, "ValueListItem493")
        ValueListItem493.ForceApplyResources = ""
        ValueListItem494.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem494, "ValueListItem494")
        ValueListItem494.ForceApplyResources = ""
        ValueListItem495.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem495, "ValueListItem495")
        ValueListItem495.ForceApplyResources = ""
        ValueListItem496.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem496, "ValueListItem496")
        ValueListItem496.ForceApplyResources = ""
        ValueListItem497.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem497, "ValueListItem497")
        ValueListItem497.ForceApplyResources = ""
        ValueListItem498.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem498, "ValueListItem498")
        ValueListItem498.ForceApplyResources = ""
        ValueListItem499.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem499, "ValueListItem499")
        ValueListItem499.ForceApplyResources = ""
        ValueListItem500.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem500, "ValueListItem500")
        ValueListItem500.ForceApplyResources = ""
        ValueListItem501.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem501, "ValueListItem501")
        ValueListItem501.ForceApplyResources = ""
        ValueListItem502.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem502, "ValueListItem502")
        ValueListItem502.ForceApplyResources = ""
        ValueListItem503.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem503, "ValueListItem503")
        ValueListItem503.ForceApplyResources = ""
        ValueListItem504.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem504, "ValueListItem504")
        ValueListItem504.ForceApplyResources = ""
        ValueListItem505.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem505, "ValueListItem505")
        ValueListItem505.ForceApplyResources = ""
        ValueListItem506.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem506, "ValueListItem506")
        ValueListItem506.ForceApplyResources = ""
        ValueListItem507.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem507, "ValueListItem507")
        ValueListItem507.ForceApplyResources = ""
        ValueListItem508.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem508, "ValueListItem508")
        ValueListItem508.ForceApplyResources = ""
        ValueListItem509.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem509, "ValueListItem509")
        ValueListItem509.ForceApplyResources = ""
        ValueListItem510.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem510, "ValueListItem510")
        ValueListItem510.ForceApplyResources = ""
        ValueListItem511.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem511, "ValueListItem511")
        ValueListItem511.ForceApplyResources = ""
        ValueListItem512.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem512, "ValueListItem512")
        ValueListItem512.ForceApplyResources = ""
        ValueListItem513.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem513, "ValueListItem513")
        ValueListItem513.ForceApplyResources = ""
        ValueListItem514.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem514, "ValueListItem514")
        ValueListItem514.ForceApplyResources = ""
        ValueListItem515.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem515, "ValueListItem515")
        ValueListItem515.ForceApplyResources = ""
        ValueListItem516.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem516, "ValueListItem516")
        ValueListItem516.ForceApplyResources = ""
        ValueListItem517.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem517, "ValueListItem517")
        ValueListItem517.ForceApplyResources = ""
        ValueListItem518.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem518, "ValueListItem518")
        ValueListItem518.ForceApplyResources = ""
        ValueListItem519.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem519, "ValueListItem519")
        ValueListItem519.ForceApplyResources = ""
        ValueListItem520.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem520, "ValueListItem520")
        ValueListItem520.ForceApplyResources = ""
        ValueListItem521.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem521, "ValueListItem521")
        ValueListItem521.ForceApplyResources = ""
        ValueListItem522.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem522, "ValueListItem522")
        ValueListItem522.ForceApplyResources = ""
        ValueListItem523.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem523, "ValueListItem523")
        ValueListItem523.ForceApplyResources = ""
        ValueListItem524.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem524, "ValueListItem524")
        ValueListItem524.ForceApplyResources = ""
        ValueListItem525.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem525, "ValueListItem525")
        ValueListItem525.ForceApplyResources = ""
        ValueListItem526.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem526, "ValueListItem526")
        ValueListItem526.ForceApplyResources = ""
        ValueListItem527.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem527, "ValueListItem527")
        ValueListItem527.ForceApplyResources = ""
        ValueListItem528.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem528, "ValueListItem528")
        ValueListItem528.ForceApplyResources = ""
        ValueListItem433.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem433, "ValueListItem433")
        ValueListItem433.ForceApplyResources = ""
        ValueListItem434.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem434, "ValueListItem434")
        ValueListItem434.ForceApplyResources = ""
        ValueListItem435.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem435, "ValueListItem435")
        ValueListItem435.ForceApplyResources = ""
        ValueListItem436.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem436, "ValueListItem436")
        ValueListItem436.ForceApplyResources = ""
        ValueListItem437.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem437, "ValueListItem437")
        ValueListItem437.ForceApplyResources = ""
        ValueListItem438.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem438, "ValueListItem438")
        ValueListItem438.ForceApplyResources = ""
        ValueListItem439.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem439, "ValueListItem439")
        ValueListItem439.ForceApplyResources = ""
        ValueListItem440.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem440, "ValueListItem440")
        ValueListItem440.ForceApplyResources = ""
        ValueListItem441.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem441, "ValueListItem441")
        ValueListItem441.ForceApplyResources = ""
        ValueListItem442.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem442, "ValueListItem442")
        ValueListItem442.ForceApplyResources = ""
        ValueListItem443.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem443, "ValueListItem443")
        ValueListItem443.ForceApplyResources = ""
        ValueListItem444.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem444, "ValueListItem444")
        ValueListItem444.ForceApplyResources = ""
        ValueListItem445.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem445, "ValueListItem445")
        ValueListItem445.ForceApplyResources = ""
        ValueListItem446.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem446, "ValueListItem446")
        ValueListItem446.ForceApplyResources = ""
        ValueListItem447.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem447, "ValueListItem447")
        ValueListItem447.ForceApplyResources = ""
        ValueListItem448.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem448, "ValueListItem448")
        ValueListItem448.ForceApplyResources = ""
        ValueListItem449.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem449, "ValueListItem449")
        ValueListItem449.ForceApplyResources = ""
        ValueListItem450.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem450, "ValueListItem450")
        ValueListItem450.ForceApplyResources = ""
        ValueListItem451.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem451, "ValueListItem451")
        ValueListItem451.ForceApplyResources = ""
        ValueListItem452.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem452, "ValueListItem452")
        ValueListItem452.ForceApplyResources = ""
        ValueListItem453.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem453, "ValueListItem453")
        ValueListItem453.ForceApplyResources = ""
        ValueListItem454.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem454, "ValueListItem454")
        ValueListItem454.ForceApplyResources = ""
        ValueListItem455.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem455, "ValueListItem455")
        ValueListItem455.ForceApplyResources = ""
        ValueListItem456.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem456, "ValueListItem456")
        ValueListItem456.ForceApplyResources = ""
        ValueListItem457.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem457, "ValueListItem457")
        ValueListItem457.ForceApplyResources = ""
        ValueListItem458.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem458, "ValueListItem458")
        ValueListItem458.ForceApplyResources = ""
        ValueListItem459.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem459, "ValueListItem459")
        ValueListItem459.ForceApplyResources = ""
        ValueListItem460.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem460, "ValueListItem460")
        ValueListItem460.ForceApplyResources = ""
        ValueListItem461.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem461, "ValueListItem461")
        ValueListItem461.ForceApplyResources = ""
        ValueListItem462.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem462, "ValueListItem462")
        ValueListItem462.ForceApplyResources = ""
        ValueListItem463.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem463, "ValueListItem463")
        ValueListItem463.ForceApplyResources = ""
        ValueListItem464.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem464, "ValueListItem464")
        ValueListItem464.ForceApplyResources = ""
        ValueListItem465.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem465, "ValueListItem465")
        ValueListItem465.ForceApplyResources = ""
        ValueListItem466.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem466, "ValueListItem466")
        ValueListItem466.ForceApplyResources = ""
        ValueListItem467.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem467, "ValueListItem467")
        ValueListItem467.ForceApplyResources = ""
        ValueListItem468.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem468, "ValueListItem468")
        ValueListItem468.ForceApplyResources = ""
        ValueListItem469.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem469, "ValueListItem469")
        ValueListItem469.ForceApplyResources = ""
        ValueListItem470.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem470, "ValueListItem470")
        ValueListItem470.ForceApplyResources = ""
        ValueListItem471.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem471, "ValueListItem471")
        ValueListItem471.ForceApplyResources = ""
        ValueListItem472.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem472, "ValueListItem472")
        ValueListItem472.ForceApplyResources = ""
        ValueListItem473.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem473, "ValueListItem473")
        ValueListItem473.ForceApplyResources = ""
        ValueListItem474.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem474, "ValueListItem474")
        ValueListItem474.ForceApplyResources = ""
        ValueListItem475.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem475, "ValueListItem475")
        ValueListItem475.ForceApplyResources = ""
        ValueListItem476.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem476, "ValueListItem476")
        ValueListItem476.ForceApplyResources = ""
        ValueListItem477.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem477, "ValueListItem477")
        ValueListItem477.ForceApplyResources = ""
        ValueListItem478.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem478, "ValueListItem478")
        ValueListItem478.ForceApplyResources = ""
        ValueListItem479.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem479, "ValueListItem479")
        ValueListItem479.ForceApplyResources = ""
        ValueListItem480.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem480, "ValueListItem480")
        ValueListItem480.ForceApplyResources = ""
        ValueListItem385.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem385, "ValueListItem385")
        ValueListItem385.ForceApplyResources = ""
        ValueListItem386.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem386, "ValueListItem386")
        ValueListItem386.ForceApplyResources = ""
        ValueListItem387.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem387, "ValueListItem387")
        ValueListItem387.ForceApplyResources = ""
        ValueListItem388.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem388, "ValueListItem388")
        ValueListItem388.ForceApplyResources = ""
        ValueListItem389.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem389, "ValueListItem389")
        ValueListItem389.ForceApplyResources = ""
        ValueListItem390.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem390, "ValueListItem390")
        ValueListItem390.ForceApplyResources = ""
        ValueListItem391.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem391, "ValueListItem391")
        ValueListItem391.ForceApplyResources = ""
        ValueListItem392.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem392, "ValueListItem392")
        ValueListItem392.ForceApplyResources = ""
        ValueListItem393.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem393, "ValueListItem393")
        ValueListItem393.ForceApplyResources = ""
        ValueListItem394.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem394, "ValueListItem394")
        ValueListItem394.ForceApplyResources = ""
        ValueListItem395.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem395, "ValueListItem395")
        ValueListItem395.ForceApplyResources = ""
        ValueListItem396.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem396, "ValueListItem396")
        ValueListItem396.ForceApplyResources = ""
        ValueListItem397.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem397, "ValueListItem397")
        ValueListItem397.ForceApplyResources = ""
        ValueListItem398.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem398, "ValueListItem398")
        ValueListItem398.ForceApplyResources = ""
        ValueListItem399.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem399, "ValueListItem399")
        ValueListItem399.ForceApplyResources = ""
        ValueListItem400.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem400, "ValueListItem400")
        ValueListItem400.ForceApplyResources = ""
        ValueListItem401.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem401, "ValueListItem401")
        ValueListItem401.ForceApplyResources = ""
        ValueListItem402.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem402, "ValueListItem402")
        ValueListItem402.ForceApplyResources = ""
        ValueListItem403.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem403, "ValueListItem403")
        ValueListItem403.ForceApplyResources = ""
        ValueListItem404.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem404, "ValueListItem404")
        ValueListItem404.ForceApplyResources = ""
        ValueListItem405.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem405, "ValueListItem405")
        ValueListItem405.ForceApplyResources = ""
        ValueListItem406.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem406, "ValueListItem406")
        ValueListItem406.ForceApplyResources = ""
        ValueListItem407.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem407, "ValueListItem407")
        ValueListItem407.ForceApplyResources = ""
        ValueListItem408.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem408, "ValueListItem408")
        ValueListItem408.ForceApplyResources = ""
        ValueListItem409.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem409, "ValueListItem409")
        ValueListItem409.ForceApplyResources = ""
        ValueListItem410.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem410, "ValueListItem410")
        ValueListItem410.ForceApplyResources = ""
        ValueListItem411.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem411, "ValueListItem411")
        ValueListItem411.ForceApplyResources = ""
        ValueListItem412.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem412, "ValueListItem412")
        ValueListItem412.ForceApplyResources = ""
        ValueListItem413.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem413, "ValueListItem413")
        ValueListItem413.ForceApplyResources = ""
        ValueListItem414.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem414, "ValueListItem414")
        ValueListItem414.ForceApplyResources = ""
        ValueListItem415.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem415, "ValueListItem415")
        ValueListItem415.ForceApplyResources = ""
        ValueListItem416.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem416, "ValueListItem416")
        ValueListItem416.ForceApplyResources = ""
        ValueListItem417.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem417, "ValueListItem417")
        ValueListItem417.ForceApplyResources = ""
        ValueListItem418.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem418, "ValueListItem418")
        ValueListItem418.ForceApplyResources = ""
        ValueListItem419.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem419, "ValueListItem419")
        ValueListItem419.ForceApplyResources = ""
        ValueListItem420.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem420, "ValueListItem420")
        ValueListItem420.ForceApplyResources = ""
        ValueListItem421.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem421, "ValueListItem421")
        ValueListItem421.ForceApplyResources = ""
        ValueListItem422.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem422, "ValueListItem422")
        ValueListItem422.ForceApplyResources = ""
        ValueListItem423.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem423, "ValueListItem423")
        ValueListItem423.ForceApplyResources = ""
        ValueListItem424.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem424, "ValueListItem424")
        ValueListItem424.ForceApplyResources = ""
        ValueListItem425.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem425, "ValueListItem425")
        ValueListItem425.ForceApplyResources = ""
        ValueListItem426.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem426, "ValueListItem426")
        ValueListItem426.ForceApplyResources = ""
        ValueListItem427.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem427, "ValueListItem427")
        ValueListItem427.ForceApplyResources = ""
        ValueListItem428.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem428, "ValueListItem428")
        ValueListItem428.ForceApplyResources = ""
        ValueListItem429.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem429, "ValueListItem429")
        ValueListItem429.ForceApplyResources = ""
        ValueListItem430.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem430, "ValueListItem430")
        ValueListItem430.ForceApplyResources = ""
        ValueListItem431.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem431, "ValueListItem431")
        ValueListItem431.ForceApplyResources = ""
        ValueListItem432.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem432, "ValueListItem432")
        ValueListItem432.ForceApplyResources = ""
        ValueListItem337.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem337, "ValueListItem337")
        ValueListItem337.ForceApplyResources = ""
        ValueListItem338.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem338, "ValueListItem338")
        ValueListItem338.ForceApplyResources = ""
        ValueListItem339.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem339, "ValueListItem339")
        ValueListItem339.ForceApplyResources = ""
        ValueListItem340.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem340, "ValueListItem340")
        ValueListItem340.ForceApplyResources = ""
        ValueListItem341.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem341, "ValueListItem341")
        ValueListItem341.ForceApplyResources = ""
        ValueListItem342.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem342, "ValueListItem342")
        ValueListItem342.ForceApplyResources = ""
        ValueListItem343.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem343, "ValueListItem343")
        ValueListItem343.ForceApplyResources = ""
        ValueListItem344.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem344, "ValueListItem344")
        ValueListItem344.ForceApplyResources = ""
        ValueListItem345.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem345, "ValueListItem345")
        ValueListItem345.ForceApplyResources = ""
        ValueListItem346.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem346, "ValueListItem346")
        ValueListItem346.ForceApplyResources = ""
        ValueListItem347.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem347, "ValueListItem347")
        ValueListItem347.ForceApplyResources = ""
        ValueListItem348.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem348, "ValueListItem348")
        ValueListItem348.ForceApplyResources = ""
        ValueListItem349.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem349, "ValueListItem349")
        ValueListItem349.ForceApplyResources = ""
        ValueListItem350.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem350, "ValueListItem350")
        ValueListItem350.ForceApplyResources = ""
        ValueListItem351.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem351, "ValueListItem351")
        ValueListItem351.ForceApplyResources = ""
        ValueListItem352.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem352, "ValueListItem352")
        ValueListItem352.ForceApplyResources = ""
        ValueListItem353.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem353, "ValueListItem353")
        ValueListItem353.ForceApplyResources = ""
        ValueListItem354.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem354, "ValueListItem354")
        ValueListItem354.ForceApplyResources = ""
        ValueListItem355.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem355, "ValueListItem355")
        ValueListItem355.ForceApplyResources = ""
        ValueListItem356.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem356, "ValueListItem356")
        ValueListItem356.ForceApplyResources = ""
        ValueListItem357.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem357, "ValueListItem357")
        ValueListItem357.ForceApplyResources = ""
        ValueListItem358.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem358, "ValueListItem358")
        ValueListItem358.ForceApplyResources = ""
        ValueListItem359.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem359, "ValueListItem359")
        ValueListItem359.ForceApplyResources = ""
        ValueListItem360.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem360, "ValueListItem360")
        ValueListItem360.ForceApplyResources = ""
        ValueListItem361.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem361, "ValueListItem361")
        ValueListItem361.ForceApplyResources = ""
        ValueListItem362.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem362, "ValueListItem362")
        ValueListItem362.ForceApplyResources = ""
        ValueListItem363.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem363, "ValueListItem363")
        ValueListItem363.ForceApplyResources = ""
        ValueListItem364.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem364, "ValueListItem364")
        ValueListItem364.ForceApplyResources = ""
        ValueListItem365.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem365, "ValueListItem365")
        ValueListItem365.ForceApplyResources = ""
        ValueListItem366.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem366, "ValueListItem366")
        ValueListItem366.ForceApplyResources = ""
        ValueListItem367.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem367, "ValueListItem367")
        ValueListItem367.ForceApplyResources = ""
        ValueListItem368.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem368, "ValueListItem368")
        ValueListItem368.ForceApplyResources = ""
        ValueListItem369.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem369, "ValueListItem369")
        ValueListItem369.ForceApplyResources = ""
        ValueListItem370.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem370, "ValueListItem370")
        ValueListItem370.ForceApplyResources = ""
        ValueListItem371.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem371, "ValueListItem371")
        ValueListItem371.ForceApplyResources = ""
        ValueListItem372.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem372, "ValueListItem372")
        ValueListItem372.ForceApplyResources = ""
        ValueListItem373.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem373, "ValueListItem373")
        ValueListItem373.ForceApplyResources = ""
        ValueListItem374.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem374, "ValueListItem374")
        ValueListItem374.ForceApplyResources = ""
        ValueListItem375.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem375, "ValueListItem375")
        ValueListItem375.ForceApplyResources = ""
        ValueListItem376.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem376, "ValueListItem376")
        ValueListItem376.ForceApplyResources = ""
        ValueListItem377.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem377, "ValueListItem377")
        ValueListItem377.ForceApplyResources = ""
        ValueListItem378.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem378, "ValueListItem378")
        ValueListItem378.ForceApplyResources = ""
        ValueListItem379.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem379, "ValueListItem379")
        ValueListItem379.ForceApplyResources = ""
        ValueListItem380.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem380, "ValueListItem380")
        ValueListItem380.ForceApplyResources = ""
        ValueListItem381.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem381, "ValueListItem381")
        ValueListItem381.ForceApplyResources = ""
        ValueListItem382.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem382, "ValueListItem382")
        ValueListItem382.ForceApplyResources = ""
        ValueListItem383.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem383, "ValueListItem383")
        ValueListItem383.ForceApplyResources = ""
        ValueListItem384.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem384, "ValueListItem384")
        ValueListItem384.ForceApplyResources = ""
        ValueListItem289.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem289, "ValueListItem289")
        ValueListItem289.ForceApplyResources = ""
        ValueListItem290.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem290, "ValueListItem290")
        ValueListItem290.ForceApplyResources = ""
        ValueListItem291.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem291, "ValueListItem291")
        ValueListItem291.ForceApplyResources = ""
        ValueListItem292.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem292, "ValueListItem292")
        ValueListItem292.ForceApplyResources = ""
        ValueListItem293.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem293, "ValueListItem293")
        ValueListItem293.ForceApplyResources = ""
        ValueListItem294.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem294, "ValueListItem294")
        ValueListItem294.ForceApplyResources = ""
        ValueListItem295.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem295, "ValueListItem295")
        ValueListItem295.ForceApplyResources = ""
        ValueListItem296.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem296, "ValueListItem296")
        ValueListItem296.ForceApplyResources = ""
        ValueListItem297.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem297, "ValueListItem297")
        ValueListItem297.ForceApplyResources = ""
        ValueListItem298.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem298, "ValueListItem298")
        ValueListItem298.ForceApplyResources = ""
        ValueListItem299.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem299, "ValueListItem299")
        ValueListItem299.ForceApplyResources = ""
        ValueListItem300.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem300, "ValueListItem300")
        ValueListItem300.ForceApplyResources = ""
        ValueListItem301.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem301, "ValueListItem301")
        ValueListItem301.ForceApplyResources = ""
        ValueListItem302.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem302, "ValueListItem302")
        ValueListItem302.ForceApplyResources = ""
        ValueListItem303.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem303, "ValueListItem303")
        ValueListItem303.ForceApplyResources = ""
        ValueListItem304.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem304, "ValueListItem304")
        ValueListItem304.ForceApplyResources = ""
        ValueListItem305.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem305, "ValueListItem305")
        ValueListItem305.ForceApplyResources = ""
        ValueListItem306.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem306, "ValueListItem306")
        ValueListItem306.ForceApplyResources = ""
        ValueListItem307.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem307, "ValueListItem307")
        ValueListItem307.ForceApplyResources = ""
        ValueListItem308.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem308, "ValueListItem308")
        ValueListItem308.ForceApplyResources = ""
        ValueListItem309.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem309, "ValueListItem309")
        ValueListItem309.ForceApplyResources = ""
        ValueListItem310.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem310, "ValueListItem310")
        ValueListItem310.ForceApplyResources = ""
        ValueListItem311.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem311, "ValueListItem311")
        ValueListItem311.ForceApplyResources = ""
        ValueListItem312.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem312, "ValueListItem312")
        ValueListItem312.ForceApplyResources = ""
        ValueListItem313.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem313, "ValueListItem313")
        ValueListItem313.ForceApplyResources = ""
        ValueListItem314.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem314, "ValueListItem314")
        ValueListItem314.ForceApplyResources = ""
        ValueListItem315.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem315, "ValueListItem315")
        ValueListItem315.ForceApplyResources = ""
        ValueListItem316.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem316, "ValueListItem316")
        ValueListItem316.ForceApplyResources = ""
        ValueListItem317.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem317, "ValueListItem317")
        ValueListItem317.ForceApplyResources = ""
        ValueListItem318.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem318, "ValueListItem318")
        ValueListItem318.ForceApplyResources = ""
        ValueListItem319.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem319, "ValueListItem319")
        ValueListItem319.ForceApplyResources = ""
        ValueListItem320.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem320, "ValueListItem320")
        ValueListItem320.ForceApplyResources = ""
        ValueListItem321.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem321, "ValueListItem321")
        ValueListItem321.ForceApplyResources = ""
        ValueListItem322.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem322, "ValueListItem322")
        ValueListItem322.ForceApplyResources = ""
        ValueListItem323.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem323, "ValueListItem323")
        ValueListItem323.ForceApplyResources = ""
        ValueListItem324.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem324, "ValueListItem324")
        ValueListItem324.ForceApplyResources = ""
        ValueListItem325.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem325, "ValueListItem325")
        ValueListItem325.ForceApplyResources = ""
        ValueListItem326.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem326, "ValueListItem326")
        ValueListItem326.ForceApplyResources = ""
        ValueListItem327.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem327, "ValueListItem327")
        ValueListItem327.ForceApplyResources = ""
        ValueListItem328.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem328, "ValueListItem328")
        ValueListItem328.ForceApplyResources = ""
        ValueListItem329.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem329, "ValueListItem329")
        ValueListItem329.ForceApplyResources = ""
        ValueListItem330.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem330, "ValueListItem330")
        ValueListItem330.ForceApplyResources = ""
        ValueListItem331.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem331, "ValueListItem331")
        ValueListItem331.ForceApplyResources = ""
        ValueListItem332.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem332, "ValueListItem332")
        ValueListItem332.ForceApplyResources = ""
        ValueListItem333.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem333, "ValueListItem333")
        ValueListItem333.ForceApplyResources = ""
        ValueListItem334.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem334, "ValueListItem334")
        ValueListItem334.ForceApplyResources = ""
        ValueListItem335.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem335, "ValueListItem335")
        ValueListItem335.ForceApplyResources = ""
        ValueListItem336.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem336, "ValueListItem336")
        ValueListItem336.ForceApplyResources = ""
        ValueListItem241.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem241, "ValueListItem241")
        ValueListItem241.ForceApplyResources = ""
        ValueListItem242.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem242, "ValueListItem242")
        ValueListItem242.ForceApplyResources = ""
        ValueListItem243.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem243, "ValueListItem243")
        ValueListItem243.ForceApplyResources = ""
        ValueListItem244.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem244, "ValueListItem244")
        ValueListItem244.ForceApplyResources = ""
        ValueListItem245.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem245, "ValueListItem245")
        ValueListItem245.ForceApplyResources = ""
        ValueListItem246.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem246, "ValueListItem246")
        ValueListItem246.ForceApplyResources = ""
        ValueListItem247.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem247, "ValueListItem247")
        ValueListItem247.ForceApplyResources = ""
        ValueListItem248.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem248, "ValueListItem248")
        ValueListItem248.ForceApplyResources = ""
        ValueListItem249.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem249, "ValueListItem249")
        ValueListItem249.ForceApplyResources = ""
        ValueListItem250.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem250, "ValueListItem250")
        ValueListItem250.ForceApplyResources = ""
        ValueListItem251.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem251, "ValueListItem251")
        ValueListItem251.ForceApplyResources = ""
        ValueListItem252.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem252, "ValueListItem252")
        ValueListItem252.ForceApplyResources = ""
        ValueListItem253.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem253, "ValueListItem253")
        ValueListItem253.ForceApplyResources = ""
        ValueListItem254.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem254, "ValueListItem254")
        ValueListItem254.ForceApplyResources = ""
        ValueListItem255.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem255, "ValueListItem255")
        ValueListItem255.ForceApplyResources = ""
        ValueListItem256.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem256, "ValueListItem256")
        ValueListItem256.ForceApplyResources = ""
        ValueListItem257.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem257, "ValueListItem257")
        ValueListItem257.ForceApplyResources = ""
        ValueListItem258.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem258, "ValueListItem258")
        ValueListItem258.ForceApplyResources = ""
        ValueListItem259.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem259, "ValueListItem259")
        ValueListItem259.ForceApplyResources = ""
        ValueListItem260.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem260, "ValueListItem260")
        ValueListItem260.ForceApplyResources = ""
        ValueListItem261.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem261, "ValueListItem261")
        ValueListItem261.ForceApplyResources = ""
        ValueListItem262.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem262, "ValueListItem262")
        ValueListItem262.ForceApplyResources = ""
        ValueListItem263.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem263, "ValueListItem263")
        ValueListItem263.ForceApplyResources = ""
        ValueListItem264.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem264, "ValueListItem264")
        ValueListItem264.ForceApplyResources = ""
        ValueListItem265.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem265, "ValueListItem265")
        ValueListItem265.ForceApplyResources = ""
        ValueListItem266.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem266, "ValueListItem266")
        ValueListItem266.ForceApplyResources = ""
        ValueListItem267.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem267, "ValueListItem267")
        ValueListItem267.ForceApplyResources = ""
        ValueListItem268.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem268, "ValueListItem268")
        ValueListItem268.ForceApplyResources = ""
        ValueListItem269.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem269, "ValueListItem269")
        ValueListItem269.ForceApplyResources = ""
        ValueListItem270.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem270, "ValueListItem270")
        ValueListItem270.ForceApplyResources = ""
        ValueListItem271.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem271, "ValueListItem271")
        ValueListItem271.ForceApplyResources = ""
        ValueListItem272.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem272, "ValueListItem272")
        ValueListItem272.ForceApplyResources = ""
        ValueListItem273.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem273, "ValueListItem273")
        ValueListItem273.ForceApplyResources = ""
        ValueListItem274.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem274, "ValueListItem274")
        ValueListItem274.ForceApplyResources = ""
        ValueListItem275.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem275, "ValueListItem275")
        ValueListItem275.ForceApplyResources = ""
        ValueListItem276.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem276, "ValueListItem276")
        ValueListItem276.ForceApplyResources = ""
        ValueListItem277.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem277, "ValueListItem277")
        ValueListItem277.ForceApplyResources = ""
        ValueListItem278.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem278, "ValueListItem278")
        ValueListItem278.ForceApplyResources = ""
        ValueListItem279.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem279, "ValueListItem279")
        ValueListItem279.ForceApplyResources = ""
        ValueListItem280.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem280, "ValueListItem280")
        ValueListItem280.ForceApplyResources = ""
        ValueListItem281.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem281, "ValueListItem281")
        ValueListItem281.ForceApplyResources = ""
        ValueListItem282.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem282, "ValueListItem282")
        ValueListItem282.ForceApplyResources = ""
        ValueListItem283.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem283, "ValueListItem283")
        ValueListItem283.ForceApplyResources = ""
        ValueListItem284.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem284, "ValueListItem284")
        ValueListItem284.ForceApplyResources = ""
        ValueListItem285.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem285, "ValueListItem285")
        ValueListItem285.ForceApplyResources = ""
        ValueListItem286.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem286, "ValueListItem286")
        ValueListItem286.ForceApplyResources = ""
        ValueListItem287.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem287, "ValueListItem287")
        ValueListItem287.ForceApplyResources = ""
        ValueListItem288.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem288, "ValueListItem288")
        ValueListItem288.ForceApplyResources = ""
        ValueListItem193.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem193, "ValueListItem193")
        ValueListItem193.ForceApplyResources = ""
        ValueListItem194.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem194, "ValueListItem194")
        ValueListItem194.ForceApplyResources = ""
        ValueListItem195.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem195, "ValueListItem195")
        ValueListItem195.ForceApplyResources = ""
        ValueListItem196.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem196, "ValueListItem196")
        ValueListItem196.ForceApplyResources = ""
        ValueListItem197.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem197, "ValueListItem197")
        ValueListItem197.ForceApplyResources = ""
        ValueListItem198.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem198, "ValueListItem198")
        ValueListItem198.ForceApplyResources = ""
        ValueListItem199.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem199, "ValueListItem199")
        ValueListItem199.ForceApplyResources = ""
        ValueListItem200.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem200, "ValueListItem200")
        ValueListItem200.ForceApplyResources = ""
        ValueListItem201.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem201, "ValueListItem201")
        ValueListItem201.ForceApplyResources = ""
        ValueListItem202.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem202, "ValueListItem202")
        ValueListItem202.ForceApplyResources = ""
        ValueListItem203.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem203, "ValueListItem203")
        ValueListItem203.ForceApplyResources = ""
        ValueListItem204.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem204, "ValueListItem204")
        ValueListItem204.ForceApplyResources = ""
        ValueListItem205.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem205, "ValueListItem205")
        ValueListItem205.ForceApplyResources = ""
        ValueListItem206.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem206, "ValueListItem206")
        ValueListItem206.ForceApplyResources = ""
        ValueListItem207.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem207, "ValueListItem207")
        ValueListItem207.ForceApplyResources = ""
        ValueListItem208.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem208, "ValueListItem208")
        ValueListItem208.ForceApplyResources = ""
        ValueListItem209.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem209, "ValueListItem209")
        ValueListItem209.ForceApplyResources = ""
        ValueListItem210.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem210, "ValueListItem210")
        ValueListItem210.ForceApplyResources = ""
        ValueListItem211.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem211, "ValueListItem211")
        ValueListItem211.ForceApplyResources = ""
        ValueListItem212.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem212, "ValueListItem212")
        ValueListItem212.ForceApplyResources = ""
        ValueListItem213.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem213, "ValueListItem213")
        ValueListItem213.ForceApplyResources = ""
        ValueListItem214.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem214, "ValueListItem214")
        ValueListItem214.ForceApplyResources = ""
        ValueListItem215.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem215, "ValueListItem215")
        ValueListItem215.ForceApplyResources = ""
        ValueListItem216.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem216, "ValueListItem216")
        ValueListItem216.ForceApplyResources = ""
        ValueListItem217.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem217, "ValueListItem217")
        ValueListItem217.ForceApplyResources = ""
        ValueListItem218.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem218, "ValueListItem218")
        ValueListItem218.ForceApplyResources = ""
        ValueListItem219.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem219, "ValueListItem219")
        ValueListItem219.ForceApplyResources = ""
        ValueListItem220.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem220, "ValueListItem220")
        ValueListItem220.ForceApplyResources = ""
        ValueListItem221.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem221, "ValueListItem221")
        ValueListItem221.ForceApplyResources = ""
        ValueListItem222.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem222, "ValueListItem222")
        ValueListItem222.ForceApplyResources = ""
        ValueListItem223.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem223, "ValueListItem223")
        ValueListItem223.ForceApplyResources = ""
        ValueListItem224.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem224, "ValueListItem224")
        ValueListItem224.ForceApplyResources = ""
        ValueListItem225.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem225, "ValueListItem225")
        ValueListItem225.ForceApplyResources = ""
        ValueListItem226.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem226, "ValueListItem226")
        ValueListItem226.ForceApplyResources = ""
        ValueListItem227.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem227, "ValueListItem227")
        ValueListItem227.ForceApplyResources = ""
        ValueListItem228.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem228, "ValueListItem228")
        ValueListItem228.ForceApplyResources = ""
        ValueListItem229.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem229, "ValueListItem229")
        ValueListItem229.ForceApplyResources = ""
        ValueListItem230.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem230, "ValueListItem230")
        ValueListItem230.ForceApplyResources = ""
        ValueListItem231.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem231, "ValueListItem231")
        ValueListItem231.ForceApplyResources = ""
        ValueListItem232.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem232, "ValueListItem232")
        ValueListItem232.ForceApplyResources = ""
        ValueListItem233.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem233, "ValueListItem233")
        ValueListItem233.ForceApplyResources = ""
        ValueListItem234.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem234, "ValueListItem234")
        ValueListItem234.ForceApplyResources = ""
        ValueListItem235.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem235, "ValueListItem235")
        ValueListItem235.ForceApplyResources = ""
        ValueListItem236.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem236, "ValueListItem236")
        ValueListItem236.ForceApplyResources = ""
        ValueListItem237.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem237, "ValueListItem237")
        ValueListItem237.ForceApplyResources = ""
        ValueListItem238.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem238, "ValueListItem238")
        ValueListItem238.ForceApplyResources = ""
        ValueListItem239.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem239, "ValueListItem239")
        ValueListItem239.ForceApplyResources = ""
        ValueListItem240.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem240, "ValueListItem240")
        ValueListItem240.ForceApplyResources = ""
        ValueListItem145.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem145, "ValueListItem145")
        ValueListItem145.ForceApplyResources = ""
        ValueListItem146.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem146, "ValueListItem146")
        ValueListItem146.ForceApplyResources = ""
        ValueListItem147.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem147, "ValueListItem147")
        ValueListItem147.ForceApplyResources = ""
        ValueListItem148.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem148, "ValueListItem148")
        ValueListItem148.ForceApplyResources = ""
        ValueListItem149.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem149, "ValueListItem149")
        ValueListItem149.ForceApplyResources = ""
        ValueListItem150.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem150, "ValueListItem150")
        ValueListItem150.ForceApplyResources = ""
        ValueListItem151.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem151, "ValueListItem151")
        ValueListItem151.ForceApplyResources = ""
        ValueListItem152.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem152, "ValueListItem152")
        ValueListItem152.ForceApplyResources = ""
        ValueListItem153.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem153, "ValueListItem153")
        ValueListItem153.ForceApplyResources = ""
        ValueListItem154.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem154, "ValueListItem154")
        ValueListItem154.ForceApplyResources = ""
        ValueListItem155.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem155, "ValueListItem155")
        ValueListItem155.ForceApplyResources = ""
        ValueListItem156.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem156, "ValueListItem156")
        ValueListItem156.ForceApplyResources = ""
        ValueListItem157.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem157, "ValueListItem157")
        ValueListItem157.ForceApplyResources = ""
        ValueListItem158.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem158, "ValueListItem158")
        ValueListItem158.ForceApplyResources = ""
        ValueListItem159.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem159, "ValueListItem159")
        ValueListItem159.ForceApplyResources = ""
        ValueListItem160.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem160, "ValueListItem160")
        ValueListItem160.ForceApplyResources = ""
        ValueListItem161.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem161, "ValueListItem161")
        ValueListItem161.ForceApplyResources = ""
        ValueListItem162.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem162, "ValueListItem162")
        ValueListItem162.ForceApplyResources = ""
        ValueListItem163.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem163, "ValueListItem163")
        ValueListItem163.ForceApplyResources = ""
        ValueListItem164.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem164, "ValueListItem164")
        ValueListItem164.ForceApplyResources = ""
        ValueListItem165.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem165, "ValueListItem165")
        ValueListItem165.ForceApplyResources = ""
        ValueListItem166.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem166, "ValueListItem166")
        ValueListItem166.ForceApplyResources = ""
        ValueListItem167.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem167, "ValueListItem167")
        ValueListItem167.ForceApplyResources = ""
        ValueListItem168.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem168, "ValueListItem168")
        ValueListItem168.ForceApplyResources = ""
        ValueListItem169.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem169, "ValueListItem169")
        ValueListItem169.ForceApplyResources = ""
        ValueListItem170.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem170, "ValueListItem170")
        ValueListItem170.ForceApplyResources = ""
        ValueListItem171.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem171, "ValueListItem171")
        ValueListItem171.ForceApplyResources = ""
        ValueListItem172.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem172, "ValueListItem172")
        ValueListItem172.ForceApplyResources = ""
        ValueListItem173.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem173, "ValueListItem173")
        ValueListItem173.ForceApplyResources = ""
        ValueListItem174.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem174, "ValueListItem174")
        ValueListItem174.ForceApplyResources = ""
        ValueListItem175.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem175, "ValueListItem175")
        ValueListItem175.ForceApplyResources = ""
        ValueListItem176.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem176, "ValueListItem176")
        ValueListItem176.ForceApplyResources = ""
        ValueListItem177.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem177, "ValueListItem177")
        ValueListItem177.ForceApplyResources = ""
        ValueListItem178.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem178, "ValueListItem178")
        ValueListItem178.ForceApplyResources = ""
        ValueListItem179.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem179, "ValueListItem179")
        ValueListItem179.ForceApplyResources = ""
        ValueListItem180.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem180, "ValueListItem180")
        ValueListItem180.ForceApplyResources = ""
        ValueListItem181.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem181, "ValueListItem181")
        ValueListItem181.ForceApplyResources = ""
        ValueListItem182.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem182, "ValueListItem182")
        ValueListItem182.ForceApplyResources = ""
        ValueListItem183.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem183, "ValueListItem183")
        ValueListItem183.ForceApplyResources = ""
        ValueListItem184.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem184, "ValueListItem184")
        ValueListItem184.ForceApplyResources = ""
        ValueListItem185.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem185, "ValueListItem185")
        ValueListItem185.ForceApplyResources = ""
        ValueListItem186.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem186, "ValueListItem186")
        ValueListItem186.ForceApplyResources = ""
        ValueListItem187.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem187, "ValueListItem187")
        ValueListItem187.ForceApplyResources = ""
        ValueListItem188.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem188, "ValueListItem188")
        ValueListItem188.ForceApplyResources = ""
        ValueListItem189.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem189, "ValueListItem189")
        ValueListItem189.ForceApplyResources = ""
        ValueListItem190.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem190, "ValueListItem190")
        ValueListItem190.ForceApplyResources = ""
        ValueListItem191.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem191, "ValueListItem191")
        ValueListItem191.ForceApplyResources = ""
        ValueListItem192.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem192, "ValueListItem192")
        ValueListItem192.ForceApplyResources = ""
        ValueListItem1.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem1, "ValueListItem1")
        ValueListItem1.ForceApplyResources = ""
        ValueListItem2.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem2, "ValueListItem2")
        ValueListItem2.ForceApplyResources = ""
        ValueListItem3.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem3, "ValueListItem3")
        ValueListItem3.ForceApplyResources = ""
        ValueListItem4.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem4, "ValueListItem4")
        ValueListItem4.ForceApplyResources = ""
        ValueListItem5.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem5, "ValueListItem5")
        ValueListItem5.ForceApplyResources = ""
        ValueListItem6.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem6, "ValueListItem6")
        ValueListItem6.ForceApplyResources = ""
        ValueListItem7.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem7, "ValueListItem7")
        ValueListItem7.ForceApplyResources = ""
        ValueListItem8.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem8, "ValueListItem8")
        ValueListItem8.ForceApplyResources = ""
        ValueListItem9.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem9, "ValueListItem9")
        ValueListItem9.ForceApplyResources = ""
        ValueListItem10.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem10, "ValueListItem10")
        ValueListItem10.ForceApplyResources = ""
        ValueListItem11.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem11, "ValueListItem11")
        ValueListItem11.ForceApplyResources = ""
        ValueListItem12.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem12, "ValueListItem12")
        ValueListItem12.ForceApplyResources = ""
        ValueListItem13.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem13, "ValueListItem13")
        ValueListItem13.ForceApplyResources = ""
        ValueListItem14.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem14, "ValueListItem14")
        ValueListItem14.ForceApplyResources = ""
        ValueListItem15.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem15, "ValueListItem15")
        ValueListItem15.ForceApplyResources = ""
        ValueListItem16.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem16, "ValueListItem16")
        ValueListItem16.ForceApplyResources = ""
        ValueListItem17.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem17, "ValueListItem17")
        ValueListItem17.ForceApplyResources = ""
        ValueListItem18.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem18, "ValueListItem18")
        ValueListItem18.ForceApplyResources = ""
        ValueListItem19.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem19, "ValueListItem19")
        ValueListItem19.ForceApplyResources = ""
        ValueListItem20.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem20, "ValueListItem20")
        ValueListItem20.ForceApplyResources = ""
        ValueListItem21.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem21, "ValueListItem21")
        ValueListItem21.ForceApplyResources = ""
        ValueListItem22.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem22, "ValueListItem22")
        ValueListItem22.ForceApplyResources = ""
        ValueListItem23.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem23, "ValueListItem23")
        ValueListItem23.ForceApplyResources = ""
        ValueListItem24.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem24, "ValueListItem24")
        ValueListItem24.ForceApplyResources = ""
        ValueListItem25.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem25, "ValueListItem25")
        ValueListItem25.ForceApplyResources = ""
        ValueListItem26.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem26, "ValueListItem26")
        ValueListItem26.ForceApplyResources = ""
        ValueListItem27.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem27, "ValueListItem27")
        ValueListItem27.ForceApplyResources = ""
        ValueListItem28.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem28, "ValueListItem28")
        ValueListItem28.ForceApplyResources = ""
        ValueListItem29.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem29, "ValueListItem29")
        ValueListItem29.ForceApplyResources = ""
        ValueListItem30.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem30, "ValueListItem30")
        ValueListItem30.ForceApplyResources = ""
        ValueListItem31.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem31, "ValueListItem31")
        ValueListItem31.ForceApplyResources = ""
        ValueListItem32.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem32, "ValueListItem32")
        ValueListItem32.ForceApplyResources = ""
        ValueListItem33.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem33, "ValueListItem33")
        ValueListItem33.ForceApplyResources = ""
        ValueListItem34.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem34, "ValueListItem34")
        ValueListItem34.ForceApplyResources = ""
        ValueListItem35.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem35, "ValueListItem35")
        ValueListItem35.ForceApplyResources = ""
        ValueListItem36.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem36, "ValueListItem36")
        ValueListItem36.ForceApplyResources = ""
        ValueListItem37.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem37, "ValueListItem37")
        ValueListItem37.ForceApplyResources = ""
        ValueListItem38.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem38, "ValueListItem38")
        ValueListItem38.ForceApplyResources = ""
        ValueListItem39.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem39, "ValueListItem39")
        ValueListItem39.ForceApplyResources = ""
        ValueListItem40.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem40, "ValueListItem40")
        ValueListItem40.ForceApplyResources = ""
        ValueListItem41.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem41, "ValueListItem41")
        ValueListItem41.ForceApplyResources = ""
        ValueListItem42.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem42, "ValueListItem42")
        ValueListItem42.ForceApplyResources = ""
        ValueListItem43.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem43, "ValueListItem43")
        ValueListItem43.ForceApplyResources = ""
        ValueListItem44.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem44, "ValueListItem44")
        ValueListItem44.ForceApplyResources = ""
        ValueListItem45.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem45, "ValueListItem45")
        ValueListItem45.ForceApplyResources = ""
        ValueListItem46.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem46, "ValueListItem46")
        ValueListItem46.ForceApplyResources = ""
        ValueListItem47.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem47, "ValueListItem47")
        ValueListItem47.ForceApplyResources = ""
        ValueListItem48.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem48, "ValueListItem48")
        ValueListItem48.ForceApplyResources = ""
        ValueListItem49.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem49, "ValueListItem49")
        ValueListItem49.ForceApplyResources = ""
        ValueListItem50.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem50, "ValueListItem50")
        ValueListItem50.ForceApplyResources = ""
        ValueListItem51.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem51, "ValueListItem51")
        ValueListItem51.ForceApplyResources = ""
        ValueListItem52.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem52, "ValueListItem52")
        ValueListItem52.ForceApplyResources = ""
        ValueListItem53.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem53, "ValueListItem53")
        ValueListItem53.ForceApplyResources = ""
        ValueListItem54.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem54, "ValueListItem54")
        ValueListItem54.ForceApplyResources = ""
        ValueListItem55.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem55, "ValueListItem55")
        ValueListItem55.ForceApplyResources = ""
        ValueListItem56.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem56, "ValueListItem56")
        ValueListItem56.ForceApplyResources = ""
        ValueListItem57.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem57, "ValueListItem57")
        ValueListItem57.ForceApplyResources = ""
        ValueListItem58.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem58, "ValueListItem58")
        ValueListItem58.ForceApplyResources = ""
        ValueListItem59.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem59, "ValueListItem59")
        ValueListItem59.ForceApplyResources = ""
        ValueListItem60.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem60, "ValueListItem60")
        ValueListItem60.ForceApplyResources = ""
        ValueListItem61.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem61, "ValueListItem61")
        ValueListItem61.ForceApplyResources = ""
        ValueListItem62.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem62, "ValueListItem62")
        ValueListItem62.ForceApplyResources = ""
        ValueListItem63.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem63, "ValueListItem63")
        ValueListItem63.ForceApplyResources = ""
        ValueListItem64.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem64, "ValueListItem64")
        ValueListItem64.ForceApplyResources = ""
        ValueListItem65.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem65, "ValueListItem65")
        ValueListItem65.ForceApplyResources = ""
        ValueListItem66.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem66, "ValueListItem66")
        ValueListItem66.ForceApplyResources = ""
        ValueListItem67.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem67, "ValueListItem67")
        ValueListItem67.ForceApplyResources = ""
        ValueListItem68.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem68, "ValueListItem68")
        ValueListItem68.ForceApplyResources = ""
        ValueListItem69.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem69, "ValueListItem69")
        ValueListItem69.ForceApplyResources = ""
        ValueListItem70.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem70, "ValueListItem70")
        ValueListItem70.ForceApplyResources = ""
        ValueListItem71.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem71, "ValueListItem71")
        ValueListItem71.ForceApplyResources = ""
        ValueListItem72.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem72, "ValueListItem72")
        ValueListItem72.ForceApplyResources = ""
        ValueListItem73.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem73, "ValueListItem73")
        ValueListItem73.ForceApplyResources = ""
        ValueListItem74.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem74, "ValueListItem74")
        ValueListItem74.ForceApplyResources = ""
        ValueListItem75.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem75, "ValueListItem75")
        ValueListItem75.ForceApplyResources = ""
        ValueListItem76.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem76, "ValueListItem76")
        ValueListItem76.ForceApplyResources = ""
        ValueListItem77.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem77, "ValueListItem77")
        ValueListItem77.ForceApplyResources = ""
        ValueListItem78.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem78, "ValueListItem78")
        ValueListItem78.ForceApplyResources = ""
        ValueListItem79.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem79, "ValueListItem79")
        ValueListItem79.ForceApplyResources = ""
        ValueListItem80.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem80, "ValueListItem80")
        ValueListItem80.ForceApplyResources = ""
        ValueListItem81.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem81, "ValueListItem81")
        ValueListItem81.ForceApplyResources = ""
        ValueListItem82.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem82, "ValueListItem82")
        ValueListItem82.ForceApplyResources = ""
        ValueListItem83.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem83, "ValueListItem83")
        ValueListItem83.ForceApplyResources = ""
        ValueListItem84.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem84, "ValueListItem84")
        ValueListItem84.ForceApplyResources = ""
        ValueListItem85.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem85, "ValueListItem85")
        ValueListItem85.ForceApplyResources = ""
        ValueListItem86.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem86, "ValueListItem86")
        ValueListItem86.ForceApplyResources = ""
        ValueListItem87.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem87, "ValueListItem87")
        ValueListItem87.ForceApplyResources = ""
        ValueListItem88.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem88, "ValueListItem88")
        ValueListItem88.ForceApplyResources = ""
        ValueListItem89.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem89, "ValueListItem89")
        ValueListItem89.ForceApplyResources = ""
        ValueListItem90.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem90, "ValueListItem90")
        ValueListItem90.ForceApplyResources = ""
        ValueListItem91.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem91, "ValueListItem91")
        ValueListItem91.ForceApplyResources = ""
        ValueListItem92.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem92, "ValueListItem92")
        ValueListItem92.ForceApplyResources = ""
        ValueListItem93.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem93, "ValueListItem93")
        ValueListItem93.ForceApplyResources = ""
        ValueListItem94.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem94, "ValueListItem94")
        ValueListItem94.ForceApplyResources = ""
        ValueListItem95.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem95, "ValueListItem95")
        ValueListItem95.ForceApplyResources = ""
        ValueListItem96.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem96, "ValueListItem96")
        ValueListItem96.ForceApplyResources = ""
        ValueListItem97.DataValue = "12:00 AM"
        resources.ApplyResources(ValueListItem97, "ValueListItem97")
        ValueListItem97.ForceApplyResources = ""
        ValueListItem98.DataValue = "12:30 AM"
        resources.ApplyResources(ValueListItem98, "ValueListItem98")
        ValueListItem98.ForceApplyResources = ""
        ValueListItem99.DataValue = "01:00 AM"
        resources.ApplyResources(ValueListItem99, "ValueListItem99")
        ValueListItem99.ForceApplyResources = ""
        ValueListItem100.DataValue = "01:30 AM"
        resources.ApplyResources(ValueListItem100, "ValueListItem100")
        ValueListItem100.ForceApplyResources = ""
        ValueListItem101.DataValue = "02:00 AM"
        resources.ApplyResources(ValueListItem101, "ValueListItem101")
        ValueListItem101.ForceApplyResources = ""
        ValueListItem102.DataValue = "02:30 AM"
        resources.ApplyResources(ValueListItem102, "ValueListItem102")
        ValueListItem102.ForceApplyResources = ""
        ValueListItem103.DataValue = "03:00 AM"
        resources.ApplyResources(ValueListItem103, "ValueListItem103")
        ValueListItem103.ForceApplyResources = ""
        ValueListItem104.DataValue = "03:30 AM"
        resources.ApplyResources(ValueListItem104, "ValueListItem104")
        ValueListItem104.ForceApplyResources = ""
        ValueListItem105.DataValue = "04:00 AM"
        resources.ApplyResources(ValueListItem105, "ValueListItem105")
        ValueListItem105.ForceApplyResources = ""
        ValueListItem106.DataValue = "04:30 AM"
        resources.ApplyResources(ValueListItem106, "ValueListItem106")
        ValueListItem106.ForceApplyResources = ""
        ValueListItem107.DataValue = "05:00 AM"
        resources.ApplyResources(ValueListItem107, "ValueListItem107")
        ValueListItem107.ForceApplyResources = ""
        ValueListItem108.DataValue = "05:30 AM"
        resources.ApplyResources(ValueListItem108, "ValueListItem108")
        ValueListItem108.ForceApplyResources = ""
        ValueListItem109.DataValue = "06:00 AM"
        resources.ApplyResources(ValueListItem109, "ValueListItem109")
        ValueListItem109.ForceApplyResources = ""
        ValueListItem110.DataValue = "06:30 AM"
        resources.ApplyResources(ValueListItem110, "ValueListItem110")
        ValueListItem110.ForceApplyResources = ""
        ValueListItem111.DataValue = "07:00 AM"
        resources.ApplyResources(ValueListItem111, "ValueListItem111")
        ValueListItem111.ForceApplyResources = ""
        ValueListItem112.DataValue = "07:30 AM"
        resources.ApplyResources(ValueListItem112, "ValueListItem112")
        ValueListItem112.ForceApplyResources = ""
        ValueListItem113.DataValue = "08:00 AM"
        resources.ApplyResources(ValueListItem113, "ValueListItem113")
        ValueListItem113.ForceApplyResources = ""
        ValueListItem114.DataValue = "08:30 AM"
        resources.ApplyResources(ValueListItem114, "ValueListItem114")
        ValueListItem114.ForceApplyResources = ""
        ValueListItem115.DataValue = "09:00 AM"
        resources.ApplyResources(ValueListItem115, "ValueListItem115")
        ValueListItem115.ForceApplyResources = ""
        ValueListItem116.DataValue = "09:30 AM"
        resources.ApplyResources(ValueListItem116, "ValueListItem116")
        ValueListItem116.ForceApplyResources = ""
        ValueListItem117.DataValue = "10:00 AM"
        resources.ApplyResources(ValueListItem117, "ValueListItem117")
        ValueListItem117.ForceApplyResources = ""
        ValueListItem118.DataValue = "10:30 AM"
        resources.ApplyResources(ValueListItem118, "ValueListItem118")
        ValueListItem118.ForceApplyResources = ""
        ValueListItem119.DataValue = "11:00 AM"
        resources.ApplyResources(ValueListItem119, "ValueListItem119")
        ValueListItem119.ForceApplyResources = ""
        ValueListItem120.DataValue = "11:30 AM"
        resources.ApplyResources(ValueListItem120, "ValueListItem120")
        ValueListItem120.ForceApplyResources = ""
        ValueListItem121.DataValue = "12:00 PM"
        resources.ApplyResources(ValueListItem121, "ValueListItem121")
        ValueListItem121.ForceApplyResources = ""
        ValueListItem122.DataValue = "12:30 PM"
        resources.ApplyResources(ValueListItem122, "ValueListItem122")
        ValueListItem122.ForceApplyResources = ""
        ValueListItem123.DataValue = "01:00 PM"
        resources.ApplyResources(ValueListItem123, "ValueListItem123")
        ValueListItem123.ForceApplyResources = ""
        ValueListItem124.DataValue = "01:30 PM"
        resources.ApplyResources(ValueListItem124, "ValueListItem124")
        ValueListItem124.ForceApplyResources = ""
        ValueListItem125.DataValue = "02:00 PM"
        resources.ApplyResources(ValueListItem125, "ValueListItem125")
        ValueListItem125.ForceApplyResources = ""
        ValueListItem126.DataValue = "02:30 PM"
        resources.ApplyResources(ValueListItem126, "ValueListItem126")
        ValueListItem126.ForceApplyResources = ""
        ValueListItem127.DataValue = "03:00 PM"
        resources.ApplyResources(ValueListItem127, "ValueListItem127")
        ValueListItem127.ForceApplyResources = ""
        ValueListItem128.DataValue = "03:30 PM"
        resources.ApplyResources(ValueListItem128, "ValueListItem128")
        ValueListItem128.ForceApplyResources = ""
        ValueListItem129.DataValue = "04:00 PM"
        resources.ApplyResources(ValueListItem129, "ValueListItem129")
        ValueListItem129.ForceApplyResources = ""
        ValueListItem130.DataValue = "04:30 PM"
        resources.ApplyResources(ValueListItem130, "ValueListItem130")
        ValueListItem130.ForceApplyResources = ""
        ValueListItem131.DataValue = "05:00 PM"
        resources.ApplyResources(ValueListItem131, "ValueListItem131")
        ValueListItem131.ForceApplyResources = ""
        ValueListItem132.DataValue = "05:30 PM"
        resources.ApplyResources(ValueListItem132, "ValueListItem132")
        ValueListItem132.ForceApplyResources = ""
        ValueListItem133.DataValue = "06:00 PM"
        resources.ApplyResources(ValueListItem133, "ValueListItem133")
        ValueListItem133.ForceApplyResources = ""
        ValueListItem134.DataValue = "06:30 PM"
        resources.ApplyResources(ValueListItem134, "ValueListItem134")
        ValueListItem134.ForceApplyResources = ""
        ValueListItem135.DataValue = "07:00 PM"
        resources.ApplyResources(ValueListItem135, "ValueListItem135")
        ValueListItem135.ForceApplyResources = ""
        ValueListItem136.DataValue = "07:30 PM"
        resources.ApplyResources(ValueListItem136, "ValueListItem136")
        ValueListItem136.ForceApplyResources = ""
        ValueListItem137.DataValue = "08:00 PM"
        resources.ApplyResources(ValueListItem137, "ValueListItem137")
        ValueListItem137.ForceApplyResources = ""
        ValueListItem138.DataValue = "08:30 PM"
        resources.ApplyResources(ValueListItem138, "ValueListItem138")
        ValueListItem138.ForceApplyResources = ""
        ValueListItem139.DataValue = "09:00 PM"
        resources.ApplyResources(ValueListItem139, "ValueListItem139")
        ValueListItem139.ForceApplyResources = ""
        ValueListItem140.DataValue = "09:30 PM"
        resources.ApplyResources(ValueListItem140, "ValueListItem140")
        ValueListItem140.ForceApplyResources = ""
        ValueListItem141.DataValue = "10:00 PM"
        resources.ApplyResources(ValueListItem141, "ValueListItem141")
        ValueListItem141.ForceApplyResources = ""
        ValueListItem142.DataValue = "10:30 PM"
        resources.ApplyResources(ValueListItem142, "ValueListItem142")
        ValueListItem142.ForceApplyResources = ""
        ValueListItem143.DataValue = "11:00 PM"
        resources.ApplyResources(ValueListItem143, "ValueListItem143")
        ValueListItem143.ForceApplyResources = ""
        ValueListItem144.DataValue = "11:30 PM"
        resources.ApplyResources(ValueListItem144, "ValueListItem144")
        ValueListItem144.ForceApplyResources = ""
        Me.TimeComboBox1.Items.AddRange(New Infragistics.Win.ValueListItem() {ValueListItem1057, ValueListItem1058, ValueListItem1059, ValueListItem1060, ValueListItem1061, ValueListItem1062, ValueListItem1063, ValueListItem1064, ValueListItem1065, ValueListItem1066, ValueListItem1067, ValueListItem1068, ValueListItem1069, ValueListItem1070, ValueListItem1071, ValueListItem1072, ValueListItem1073, ValueListItem1074, ValueListItem1075, ValueListItem1076, ValueListItem1077, ValueListItem1078, ValueListItem1079, ValueListItem1080, ValueListItem1081, ValueListItem1082, ValueListItem1083, ValueListItem1084, ValueListItem1085, ValueListItem1086, ValueListItem1087, ValueListItem1088, ValueListItem1089, ValueListItem1090, ValueListItem1091, ValueListItem1092, ValueListItem1093, ValueListItem1094, ValueListItem1095, ValueListItem1096, ValueListItem1097, ValueListItem1098, ValueListItem1099, ValueListItem1100, ValueListItem1101, ValueListItem1102, ValueListItem1103, ValueListItem1104, ValueListItem1009, ValueListItem1010, ValueListItem1011, ValueListItem1012, ValueListItem1013, ValueListItem1014, ValueListItem1015, ValueListItem1016, ValueListItem1017, ValueListItem1018, ValueListItem1019, ValueListItem1020, ValueListItem1021, ValueListItem1022, ValueListItem1023, ValueListItem1024, ValueListItem1025, ValueListItem1026, ValueListItem1027, ValueListItem1028, ValueListItem1029, ValueListItem1030, ValueListItem1031, ValueListItem1032, ValueListItem1033, ValueListItem1034, ValueListItem1035, ValueListItem1036, ValueListItem1037, ValueListItem1038, ValueListItem1039, ValueListItem1040, ValueListItem1041, ValueListItem1042, ValueListItem1043, ValueListItem1044, ValueListItem1045, ValueListItem1046, ValueListItem1047, ValueListItem1048, ValueListItem1049, ValueListItem1050, ValueListItem1051, ValueListItem1052, ValueListItem1053, ValueListItem1054, ValueListItem1055, ValueListItem1056, ValueListItem961, ValueListItem962, ValueListItem963, ValueListItem964, ValueListItem965, ValueListItem966, ValueListItem967, ValueListItem968, ValueListItem969, ValueListItem970, ValueListItem971, ValueListItem972, ValueListItem973, ValueListItem974, ValueListItem975, ValueListItem976, ValueListItem977, ValueListItem978, ValueListItem979, ValueListItem980, ValueListItem981, ValueListItem982, ValueListItem983, ValueListItem984, ValueListItem985, ValueListItem986, ValueListItem987, ValueListItem988, ValueListItem989, ValueListItem990, ValueListItem991, ValueListItem992, ValueListItem993, ValueListItem994, ValueListItem995, ValueListItem996, ValueListItem997, ValueListItem998, ValueListItem999, ValueListItem1000, ValueListItem1001, ValueListItem1002, ValueListItem1003, ValueListItem1004, ValueListItem1005, ValueListItem1006, ValueListItem1007, ValueListItem1008, ValueListItem913, ValueListItem914, ValueListItem915, ValueListItem916, ValueListItem917, ValueListItem918, ValueListItem919, ValueListItem920, ValueListItem921, ValueListItem922, ValueListItem923, ValueListItem924, ValueListItem925, ValueListItem926, ValueListItem927, ValueListItem928, ValueListItem929, ValueListItem930, ValueListItem931, ValueListItem932, ValueListItem933, ValueListItem934, ValueListItem935, ValueListItem936, ValueListItem937, ValueListItem938, ValueListItem939, ValueListItem940, ValueListItem941, ValueListItem942, ValueListItem943, ValueListItem944, ValueListItem945, ValueListItem946, ValueListItem947, ValueListItem948, ValueListItem949, ValueListItem950, ValueListItem951, ValueListItem952, ValueListItem953, ValueListItem954, ValueListItem955, ValueListItem956, ValueListItem957, ValueListItem958, ValueListItem959, ValueListItem960, ValueListItem865, ValueListItem866, ValueListItem867, ValueListItem868, ValueListItem869, ValueListItem870, ValueListItem871, ValueListItem872, ValueListItem873, ValueListItem874, ValueListItem875, ValueListItem876, ValueListItem877, ValueListItem878, ValueListItem879, ValueListItem880, ValueListItem881, ValueListItem882, ValueListItem883, ValueListItem884, ValueListItem885, ValueListItem886, ValueListItem887, ValueListItem888, ValueListItem889, ValueListItem890, ValueListItem891, ValueListItem892, ValueListItem893, ValueListItem894, ValueListItem895, ValueListItem896, ValueListItem897, ValueListItem898, ValueListItem899, ValueListItem900, ValueListItem901, ValueListItem902, ValueListItem903, ValueListItem904, ValueListItem905, ValueListItem906, ValueListItem907, ValueListItem908, ValueListItem909, ValueListItem910, ValueListItem911, ValueListItem912, ValueListItem817, ValueListItem818, ValueListItem819, ValueListItem820, ValueListItem821, ValueListItem822, ValueListItem823, ValueListItem824, ValueListItem825, ValueListItem826, ValueListItem827, ValueListItem828, ValueListItem829, ValueListItem830, ValueListItem831, ValueListItem832, ValueListItem833, ValueListItem834, ValueListItem835, ValueListItem836, ValueListItem837, ValueListItem838, ValueListItem839, ValueListItem840, ValueListItem841, ValueListItem842, ValueListItem843, ValueListItem844, ValueListItem845, ValueListItem846, ValueListItem847, ValueListItem848, ValueListItem849, ValueListItem850, ValueListItem851, ValueListItem852, ValueListItem853, ValueListItem854, ValueListItem855, ValueListItem856, ValueListItem857, ValueListItem858, ValueListItem859, ValueListItem860, ValueListItem861, ValueListItem862, ValueListItem863, ValueListItem864, ValueListItem769, ValueListItem770, ValueListItem771, ValueListItem772, ValueListItem773, ValueListItem774, ValueListItem775, ValueListItem776, ValueListItem777, ValueListItem778, ValueListItem779, ValueListItem780, ValueListItem781, ValueListItem782, ValueListItem783, ValueListItem784, ValueListItem785, ValueListItem786, ValueListItem787, ValueListItem788, ValueListItem789, ValueListItem790, ValueListItem791, ValueListItem792, ValueListItem793, ValueListItem794, ValueListItem795, ValueListItem796, ValueListItem797, ValueListItem798, ValueListItem799, ValueListItem800, ValueListItem801, ValueListItem802, ValueListItem803, ValueListItem804, ValueListItem805, ValueListItem806, ValueListItem807, ValueListItem808, ValueListItem809, ValueListItem810, ValueListItem811, ValueListItem812, ValueListItem813, ValueListItem814, ValueListItem815, ValueListItem816, ValueListItem721, ValueListItem722, ValueListItem723, ValueListItem724, ValueListItem725, ValueListItem726, ValueListItem727, ValueListItem728, ValueListItem729, ValueListItem730, ValueListItem731, ValueListItem732, ValueListItem733, ValueListItem734, ValueListItem735, ValueListItem736, ValueListItem737, ValueListItem738, ValueListItem739, ValueListItem740, ValueListItem741, ValueListItem742, ValueListItem743, ValueListItem744, ValueListItem745, ValueListItem746, ValueListItem747, ValueListItem748, ValueListItem749, ValueListItem750, ValueListItem751, ValueListItem752, ValueListItem753, ValueListItem754, ValueListItem755, ValueListItem756, ValueListItem757, ValueListItem758, ValueListItem759, ValueListItem760, ValueListItem761, ValueListItem762, ValueListItem763, ValueListItem764, ValueListItem765, ValueListItem766, ValueListItem767, ValueListItem768, ValueListItem673, ValueListItem674, ValueListItem675, ValueListItem676, ValueListItem677, ValueListItem678, ValueListItem679, ValueListItem680, ValueListItem681, ValueListItem682, ValueListItem683, ValueListItem684, ValueListItem685, ValueListItem686, ValueListItem687, ValueListItem688, ValueListItem689, ValueListItem690, ValueListItem691, ValueListItem692, ValueListItem693, ValueListItem694, ValueListItem695, ValueListItem696, ValueListItem697, ValueListItem698, ValueListItem699, ValueListItem700, ValueListItem701, ValueListItem702, ValueListItem703, ValueListItem704, ValueListItem705, ValueListItem706, ValueListItem707, ValueListItem708, ValueListItem709, ValueListItem710, ValueListItem711, ValueListItem712, ValueListItem713, ValueListItem714, ValueListItem715, ValueListItem716, ValueListItem717, ValueListItem718, ValueListItem719, ValueListItem720, ValueListItem625, ValueListItem626, ValueListItem627, ValueListItem628, ValueListItem629, ValueListItem630, ValueListItem631, ValueListItem632, ValueListItem633, ValueListItem634, ValueListItem635, ValueListItem636, ValueListItem637, ValueListItem638, ValueListItem639, ValueListItem640, ValueListItem641, ValueListItem642, ValueListItem643, ValueListItem644, ValueListItem645, ValueListItem646, ValueListItem647, ValueListItem648, ValueListItem649, ValueListItem650, ValueListItem651, ValueListItem652, ValueListItem653, ValueListItem654, ValueListItem655, ValueListItem656, ValueListItem657, ValueListItem658, ValueListItem659, ValueListItem660, ValueListItem661, ValueListItem662, ValueListItem663, ValueListItem664, ValueListItem665, ValueListItem666, ValueListItem667, ValueListItem668, ValueListItem669, ValueListItem670, ValueListItem671, ValueListItem672, ValueListItem577, ValueListItem578, ValueListItem579, ValueListItem580, ValueListItem581, ValueListItem582, ValueListItem583, ValueListItem584, ValueListItem585, ValueListItem586, ValueListItem587, ValueListItem588, ValueListItem589, ValueListItem590, ValueListItem591, ValueListItem592, ValueListItem593, ValueListItem594, ValueListItem595, ValueListItem596, ValueListItem597, ValueListItem598, ValueListItem599, ValueListItem600, ValueListItem601, ValueListItem602, ValueListItem603, ValueListItem604, ValueListItem605, ValueListItem606, ValueListItem607, ValueListItem608, ValueListItem609, ValueListItem610, ValueListItem611, ValueListItem612, ValueListItem613, ValueListItem614, ValueListItem615, ValueListItem616, ValueListItem617, ValueListItem618, ValueListItem619, ValueListItem620, ValueListItem621, ValueListItem622, ValueListItem623, ValueListItem624, ValueListItem529, ValueListItem530, ValueListItem531, ValueListItem532, ValueListItem533, ValueListItem534, ValueListItem535, ValueListItem536, ValueListItem537, ValueListItem538, ValueListItem539, ValueListItem540, ValueListItem541, ValueListItem542, ValueListItem543, ValueListItem544, ValueListItem545, ValueListItem546, ValueListItem547, ValueListItem548, ValueListItem549, ValueListItem550, ValueListItem551, ValueListItem552, ValueListItem553, ValueListItem554, ValueListItem555, ValueListItem556, ValueListItem557, ValueListItem558, ValueListItem559, ValueListItem560, ValueListItem561, ValueListItem562, ValueListItem563, ValueListItem564, ValueListItem565, ValueListItem566, ValueListItem567, ValueListItem568, ValueListItem569, ValueListItem570, ValueListItem571, ValueListItem572, ValueListItem573, ValueListItem574, ValueListItem575, ValueListItem576, ValueListItem481, ValueListItem482, ValueListItem483, ValueListItem484, ValueListItem485, ValueListItem486, ValueListItem487, ValueListItem488, ValueListItem489, ValueListItem490, ValueListItem491, ValueListItem492, ValueListItem493, ValueListItem494, ValueListItem495, ValueListItem496, ValueListItem497, ValueListItem498, ValueListItem499, ValueListItem500, ValueListItem501, ValueListItem502, ValueListItem503, ValueListItem504, ValueListItem505, ValueListItem506, ValueListItem507, ValueListItem508, ValueListItem509, ValueListItem510, ValueListItem511, ValueListItem512, ValueListItem513, ValueListItem514, ValueListItem515, ValueListItem516, ValueListItem517, ValueListItem518, ValueListItem519, ValueListItem520, ValueListItem521, ValueListItem522, ValueListItem523, ValueListItem524, ValueListItem525, ValueListItem526, ValueListItem527, ValueListItem528, ValueListItem433, ValueListItem434, ValueListItem435, ValueListItem436, ValueListItem437, ValueListItem438, ValueListItem439, ValueListItem440, ValueListItem441, ValueListItem442, ValueListItem443, ValueListItem444, ValueListItem445, ValueListItem446, ValueListItem447, ValueListItem448, ValueListItem449, ValueListItem450, ValueListItem451, ValueListItem452, ValueListItem453, ValueListItem454, ValueListItem455, ValueListItem456, ValueListItem457, ValueListItem458, ValueListItem459, ValueListItem460, ValueListItem461, ValueListItem462, ValueListItem463, ValueListItem464, ValueListItem465, ValueListItem466, ValueListItem467, ValueListItem468, ValueListItem469, ValueListItem470, ValueListItem471, ValueListItem472, ValueListItem473, ValueListItem474, ValueListItem475, ValueListItem476, ValueListItem477, ValueListItem478, ValueListItem479, ValueListItem480, ValueListItem385, ValueListItem386, ValueListItem387, ValueListItem388, ValueListItem389, ValueListItem390, ValueListItem391, ValueListItem392, ValueListItem393, ValueListItem394, ValueListItem395, ValueListItem396, ValueListItem397, ValueListItem398, ValueListItem399, ValueListItem400, ValueListItem401, ValueListItem402, ValueListItem403, ValueListItem404, ValueListItem405, ValueListItem406, ValueListItem407, ValueListItem408, ValueListItem409, ValueListItem410, ValueListItem411, ValueListItem412, ValueListItem413, ValueListItem414, ValueListItem415, ValueListItem416, ValueListItem417, ValueListItem418, ValueListItem419, ValueListItem420, ValueListItem421, ValueListItem422, ValueListItem423, ValueListItem424, ValueListItem425, ValueListItem426, ValueListItem427, ValueListItem428, ValueListItem429, ValueListItem430, ValueListItem431, ValueListItem432, ValueListItem337, ValueListItem338, ValueListItem339, ValueListItem340, ValueListItem341, ValueListItem342, ValueListItem343, ValueListItem344, ValueListItem345, ValueListItem346, ValueListItem347, ValueListItem348, ValueListItem349, ValueListItem350, ValueListItem351, ValueListItem352, ValueListItem353, ValueListItem354, ValueListItem355, ValueListItem356, ValueListItem357, ValueListItem358, ValueListItem359, ValueListItem360, ValueListItem361, ValueListItem362, ValueListItem363, ValueListItem364, ValueListItem365, ValueListItem366, ValueListItem367, ValueListItem368, ValueListItem369, ValueListItem370, ValueListItem371, ValueListItem372, ValueListItem373, ValueListItem374, ValueListItem375, ValueListItem376, ValueListItem377, ValueListItem378, ValueListItem379, ValueListItem380, ValueListItem381, ValueListItem382, ValueListItem383, ValueListItem384, ValueListItem289, ValueListItem290, ValueListItem291, ValueListItem292, ValueListItem293, ValueListItem294, ValueListItem295, ValueListItem296, ValueListItem297, ValueListItem298, ValueListItem299, ValueListItem300, ValueListItem301, ValueListItem302, ValueListItem303, ValueListItem304, ValueListItem305, ValueListItem306, ValueListItem307, ValueListItem308, ValueListItem309, ValueListItem310, ValueListItem311, ValueListItem312, ValueListItem313, ValueListItem314, ValueListItem315, ValueListItem316, ValueListItem317, ValueListItem318, ValueListItem319, ValueListItem320, ValueListItem321, ValueListItem322, ValueListItem323, ValueListItem324, ValueListItem325, ValueListItem326, ValueListItem327, ValueListItem328, ValueListItem329, ValueListItem330, ValueListItem331, ValueListItem332, ValueListItem333, ValueListItem334, ValueListItem335, ValueListItem336, ValueListItem241, ValueListItem242, ValueListItem243, ValueListItem244, ValueListItem245, ValueListItem246, ValueListItem247, ValueListItem248, ValueListItem249, ValueListItem250, ValueListItem251, ValueListItem252, ValueListItem253, ValueListItem254, ValueListItem255, ValueListItem256, ValueListItem257, ValueListItem258, ValueListItem259, ValueListItem260, ValueListItem261, ValueListItem262, ValueListItem263, ValueListItem264, ValueListItem265, ValueListItem266, ValueListItem267, ValueListItem268, ValueListItem269, ValueListItem270, ValueListItem271, ValueListItem272, ValueListItem273, ValueListItem274, ValueListItem275, ValueListItem276, ValueListItem277, ValueListItem278, ValueListItem279, ValueListItem280, ValueListItem281, ValueListItem282, ValueListItem283, ValueListItem284, ValueListItem285, ValueListItem286, ValueListItem287, ValueListItem288, ValueListItem193, ValueListItem194, ValueListItem195, ValueListItem196, ValueListItem197, ValueListItem198, ValueListItem199, ValueListItem200, ValueListItem201, ValueListItem202, ValueListItem203, ValueListItem204, ValueListItem205, ValueListItem206, ValueListItem207, ValueListItem208, ValueListItem209, ValueListItem210, ValueListItem211, ValueListItem212, ValueListItem213, ValueListItem214, ValueListItem215, ValueListItem216, ValueListItem217, ValueListItem218, ValueListItem219, ValueListItem220, ValueListItem221, ValueListItem222, ValueListItem223, ValueListItem224, ValueListItem225, ValueListItem226, ValueListItem227, ValueListItem228, ValueListItem229, ValueListItem230, ValueListItem231, ValueListItem232, ValueListItem233, ValueListItem234, ValueListItem235, ValueListItem236, ValueListItem237, ValueListItem238, ValueListItem239, ValueListItem240, ValueListItem145, ValueListItem146, ValueListItem147, ValueListItem148, ValueListItem149, ValueListItem150, ValueListItem151, ValueListItem152, ValueListItem153, ValueListItem154, ValueListItem155, ValueListItem156, ValueListItem157, ValueListItem158, ValueListItem159, ValueListItem160, ValueListItem161, ValueListItem162, ValueListItem163, ValueListItem164, ValueListItem165, ValueListItem166, ValueListItem167, ValueListItem168, ValueListItem169, ValueListItem170, ValueListItem171, ValueListItem172, ValueListItem173, ValueListItem174, ValueListItem175, ValueListItem176, ValueListItem177, ValueListItem178, ValueListItem179, ValueListItem180, ValueListItem181, ValueListItem182, ValueListItem183, ValueListItem184, ValueListItem185, ValueListItem186, ValueListItem187, ValueListItem188, ValueListItem189, ValueListItem190, ValueListItem191, ValueListItem192, ValueListItem1, ValueListItem2, ValueListItem3, ValueListItem4, ValueListItem5, ValueListItem6, ValueListItem7, ValueListItem8, ValueListItem9, ValueListItem10, ValueListItem11, ValueListItem12, ValueListItem13, ValueListItem14, ValueListItem15, ValueListItem16, ValueListItem17, ValueListItem18, ValueListItem19, ValueListItem20, ValueListItem21, ValueListItem22, ValueListItem23, ValueListItem24, ValueListItem25, ValueListItem26, ValueListItem27, ValueListItem28, ValueListItem29, ValueListItem30, ValueListItem31, ValueListItem32, ValueListItem33, ValueListItem34, ValueListItem35, ValueListItem36, ValueListItem37, ValueListItem38, ValueListItem39, ValueListItem40, ValueListItem41, ValueListItem42, ValueListItem43, ValueListItem44, ValueListItem45, ValueListItem46, ValueListItem47, ValueListItem48, ValueListItem49, ValueListItem50, ValueListItem51, ValueListItem52, ValueListItem53, ValueListItem54, ValueListItem55, ValueListItem56, ValueListItem57, ValueListItem58, ValueListItem59, ValueListItem60, ValueListItem61, ValueListItem62, ValueListItem63, ValueListItem64, ValueListItem65, ValueListItem66, ValueListItem67, ValueListItem68, ValueListItem69, ValueListItem70, ValueListItem71, ValueListItem72, ValueListItem73, ValueListItem74, ValueListItem75, ValueListItem76, ValueListItem77, ValueListItem78, ValueListItem79, ValueListItem80, ValueListItem81, ValueListItem82, ValueListItem83, ValueListItem84, ValueListItem85, ValueListItem86, ValueListItem87, ValueListItem88, ValueListItem89, ValueListItem90, ValueListItem91, ValueListItem92, ValueListItem93, ValueListItem94, ValueListItem95, ValueListItem96, ValueListItem97, ValueListItem98, ValueListItem99, ValueListItem100, ValueListItem101, ValueListItem102, ValueListItem103, ValueListItem104, ValueListItem105, ValueListItem106, ValueListItem107, ValueListItem108, ValueListItem109, ValueListItem110, ValueListItem111, ValueListItem112, ValueListItem113, ValueListItem114, ValueListItem115, ValueListItem116, ValueListItem117, ValueListItem118, ValueListItem119, ValueListItem120, ValueListItem121, ValueListItem122, ValueListItem123, ValueListItem124, ValueListItem125, ValueListItem126, ValueListItem127, ValueListItem128, ValueListItem129, ValueListItem130, ValueListItem131, ValueListItem132, ValueListItem133, ValueListItem134, ValueListItem135, ValueListItem136, ValueListItem137, ValueListItem138, ValueListItem139, ValueListItem140, ValueListItem141, ValueListItem142, ValueListItem143, ValueListItem144})
        Me.TimeComboBox1.minute = 0
        Me.TimeComboBox1.Name = "TimeComboBox1"
        Me.TimeComboBox1.spanInterval = 30
        '
        'grdPosItems
        '
        Me.grdPosItems.CalcManager = Me.UltraCalcManager1
        Me.grdPosItems.DataSource = Me.UltraDataSource1
        Appearance24.BackColor = System.Drawing.Color.White
        Appearance24.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance24.BackGradientStyle = Infragistics.Win.GradientStyle.ForwardDiagonal
        resources.ApplyResources(Appearance24.FontData, "Appearance24.FontData")
        resources.ApplyResources(Appearance24, "Appearance24")
        Appearance24.ForceApplyResources = "FontData|"
        Me.grdPosItems.DisplayLayout.Appearance = Appearance24
        UltraGridColumn1.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn1.Header.VisiblePosition = 0
        UltraGridColumn1.Hidden = True
        UltraGridColumn2.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn2.Header.VisiblePosition = 1
        UltraGridColumn2.Hidden = True
        UltraGridColumn3.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn3.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(UltraGridColumn3.Header, "UltraGridColumn3.Header")
        UltraGridColumn3.Header.VisiblePosition = 2
        UltraGridColumn3.Width = 92
        UltraGridColumn3.ForceApplyResources = "Header"
        Appearance11.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        UltraGridColumn4.CellAppearance = Appearance11
        resources.ApplyResources(UltraGridColumn4.Header, "UltraGridColumn4.Header")
        UltraGridColumn4.Header.VisiblePosition = 8
        UltraGridColumn4.Hidden = True
        UltraGridColumn4.ForceApplyResources = "Header"
        UltraGridColumn5.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn5.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(UltraGridColumn5.Header, "UltraGridColumn5.Header")
        UltraGridColumn5.Header.VisiblePosition = 3
        UltraGridColumn5.Width = 251
        UltraGridColumn5.ForceApplyResources = "Header"
        UltraGridColumn6.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn6.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(UltraGridColumn6.Header, "UltraGridColumn6.Header")
        UltraGridColumn6.Header.VisiblePosition = 4
        UltraGridColumn6.Width = 159
        UltraGridColumn6.ForceApplyResources = "Header"
        UltraGridColumn7.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        UltraGridColumn7.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(UltraGridColumn7.Header, "UltraGridColumn7.Header")
        UltraGridColumn7.Header.VisiblePosition = 5
        UltraGridColumn7.Width = 53
        UltraGridColumn7.ForceApplyResources = "Header"
        Appearance12.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        resources.ApplyResources(Appearance12, "Appearance12")
        Appearance12.ForceApplyResources = ""
        UltraGridColumn8.CellAppearance = Appearance12
        resources.ApplyResources(UltraGridColumn8, "UltraGridColumn8")
        resources.ApplyResources(Appearance13, "Appearance13")
        Appearance13.ForceApplyResources = ""
        UltraGridColumn8.Header.Appearance = Appearance13
        resources.ApplyResources(UltraGridColumn8.Header, "UltraGridColumn8.Header")
        UltraGridColumn8.Header.VisiblePosition = 7
        UltraGridColumn8.Width = 82
        UltraGridColumn8.ForceApplyResources = "|Header"
        Appearance14.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        resources.ApplyResources(Appearance14, "Appearance14")
        Appearance14.ForceApplyResources = ""
        UltraGridColumn9.CellAppearance = Appearance14
        resources.ApplyResources(UltraGridColumn9, "UltraGridColumn9")
        resources.ApplyResources(Appearance16, "Appearance16")
        Appearance16.ForceApplyResources = ""
        UltraGridColumn9.Header.Appearance = Appearance16
        resources.ApplyResources(UltraGridColumn9.Header, "UltraGridColumn9.Header")
        UltraGridColumn9.Header.VisiblePosition = 6
        UltraGridColumn9.Width = 61
        UltraGridColumn9.ForceApplyResources = "|Header"
        UltraGridColumn10.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance17, "Appearance17")
        Appearance17.ForceApplyResources = ""
        UltraGridColumn10.CellAppearance = Appearance17
        UltraGridColumn10.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.RowSelect
        resources.ApplyResources(UltraGridColumn10, "UltraGridColumn10")
        UltraGridColumn10.Formula = "[unit_price] * [qty]"
        resources.ApplyResources(Appearance18, "Appearance18")
        Appearance18.ForceApplyResources = ""
        UltraGridColumn10.Header.Appearance = Appearance18
        resources.ApplyResources(UltraGridColumn10.Header, "UltraGridColumn10.Header")
        UltraGridColumn10.Header.VisiblePosition = 9
        UltraGridColumn10.Hidden = True
        UltraGridColumn10.TabStop = False
        UltraGridColumn10.Width = 92
        UltraGridColumn10.ForceApplyResources = "|Header"
        UltraGridColumn11.CellActivation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
        resources.ApplyResources(Appearance19, "Appearance19")
        Appearance19.ForceApplyResources = ""
        UltraGridColumn11.CellAppearance = Appearance19
        resources.ApplyResources(UltraGridColumn11, "UltraGridColumn11")
        UltraGridColumn11.Formula = "if( [sub_total] >= [pos_price] , [sub_total] - [pos_price] , 0 )"
        resources.ApplyResources(Appearance20, "Appearance20")
        Appearance20.ForceApplyResources = ""
        UltraGridColumn11.Header.Appearance = Appearance20
        resources.ApplyResources(UltraGridColumn11.Header, "UltraGridColumn11.Header")
        UltraGridColumn11.Header.VisiblePosition = 10
        UltraGridColumn11.Hidden = True
        UltraGridColumn11.TabStop = False
        UltraGridColumn11.ForceApplyResources = "|Header"
        Appearance25.BackColor = System.Drawing.Color.FromArgb(CType(CType(204, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(204, Byte), Integer))
        resources.ApplyResources(Appearance25, "Appearance25")
        Appearance25.ForceApplyResources = ""
        UltraGridColumn12.CellAppearance = Appearance25
        resources.ApplyResources(UltraGridColumn12, "UltraGridColumn12")
        resources.ApplyResources(Appearance26, "Appearance26")
        Appearance26.ForceApplyResources = ""
        UltraGridColumn12.Header.Appearance = Appearance26
        resources.ApplyResources(UltraGridColumn12.Header, "UltraGridColumn12.Header")
        UltraGridColumn12.Header.VisiblePosition = 11
        UltraGridColumn12.ForceApplyResources = "|Header"
        UltraGridBand1.Columns.AddRange(New Object() {UltraGridColumn1, UltraGridColumn2, UltraGridColumn3, UltraGridColumn4, UltraGridColumn5, UltraGridColumn6, UltraGridColumn7, UltraGridColumn8, UltraGridColumn9, UltraGridColumn10, UltraGridColumn11, UltraGridColumn12})
        UltraGridBand1.Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        Me.grdPosItems.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.grdPosItems.DisplayLayout.InterBandSpacing = 10
        Appearance29.BackColor = System.Drawing.Color.Transparent
        resources.ApplyResources(Appearance29.FontData, "Appearance29.FontData")
        resources.ApplyResources(Appearance29, "Appearance29")
        Appearance29.ForceApplyResources = "FontData|"
        Me.grdPosItems.DisplayLayout.Override.CardAreaAppearance = Appearance29
        Appearance30.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance30.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance30.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance30.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance30, "Appearance30")
        Appearance30.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
        resources.ApplyResources(Appearance30.FontData, "Appearance30.FontData")
        Appearance30.ForceApplyResources = "FontData|"
        Me.grdPosItems.DisplayLayout.Override.HeaderAppearance = Appearance30
        Appearance31.BorderColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        resources.ApplyResources(Appearance31.FontData, "Appearance31.FontData")
        resources.ApplyResources(Appearance31, "Appearance31")
        Appearance31.ForceApplyResources = "FontData|"
        Me.grdPosItems.DisplayLayout.Override.RowAppearance = Appearance31
        Appearance32.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance32.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance32.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        resources.ApplyResources(Appearance32.FontData, "Appearance32.FontData")
        resources.ApplyResources(Appearance32, "Appearance32")
        Appearance32.ForceApplyResources = "FontData|"
        Me.grdPosItems.DisplayLayout.Override.RowSelectorAppearance = Appearance32
        Me.grdPosItems.DisplayLayout.Override.RowSelectorWidth = 12
        Me.grdPosItems.DisplayLayout.Override.RowSpacingBefore = 2
        Appearance33.BackColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Appearance33.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(199, Byte), Integer))
        Appearance33.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance33.ForeColor = System.Drawing.Color.Black
        resources.ApplyResources(Appearance33.FontData, "Appearance33.FontData")
        resources.ApplyResources(Appearance33, "Appearance33")
        Appearance33.ForceApplyResources = "FontData|"
        Me.grdPosItems.DisplayLayout.Override.SelectedRowAppearance = Appearance33
        Me.grdPosItems.DisplayLayout.Override.WrapHeaderText = Infragistics.Win.DefaultableBoolean.[False]
        Me.grdPosItems.DisplayLayout.RowConnectorColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(131, Byte), Integer))
        Me.grdPosItems.DisplayLayout.RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Solid
        Me.grdPosItems.DisplayLayout.ViewStyle = Infragistics.Win.UltraWinGrid.ViewStyle.SingleBand
        resources.ApplyResources(Me.grdPosItems, "grdPosItems")
        Me.grdPosItems.Name = "grdPosItems"
        Me.grdPosItems.SyncWithCurrencyManager = False
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.Panel7)
        resources.ApplyResources(Me.Panel6, "Panel6")
        Me.Panel6.Name = "Panel6"
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.txtTotalPrice)
        Me.Panel7.Controls.Add(Me.lblTotalPrice)
        Me.Panel7.Controls.Add(Me.txtItemCount)
        Me.Panel7.Controls.Add(Me.UltraLabel15)
        Me.Panel7.Controls.Add(Me.btnRemoveItem)
        Me.Panel7.Controls.Add(Me.btnAddItem)
        resources.ApplyResources(Me.Panel7, "Panel7")
        Me.Panel7.Name = "Panel7"
        '
        'txtTotalPrice
        '
        resources.ApplyResources(Appearance2, "Appearance2")
        resources.ApplyResources(Appearance2.FontData, "Appearance2.FontData")
        Appearance2.ForceApplyResources = "FontData|"
        Me.txtTotalPrice.Appearance = Appearance2
        resources.ApplyResources(Me.txtTotalPrice, "txtTotalPrice")
        Me.txtTotalPrice.Name = "txtTotalPrice"
        '
        'lblTotalPrice
        '
        resources.ApplyResources(Appearance3, "Appearance3")
        resources.ApplyResources(Appearance3.FontData, "Appearance3.FontData")
        Appearance3.ForceApplyResources = "FontData|"
        Me.lblTotalPrice.Appearance = Appearance3
        resources.ApplyResources(Me.lblTotalPrice, "lblTotalPrice")
        Me.lblTotalPrice.Name = "lblTotalPrice"
        '
        'txtItemCount
        '
        resources.ApplyResources(Appearance4, "Appearance4")
        resources.ApplyResources(Appearance4.FontData, "Appearance4.FontData")
        Appearance4.ForceApplyResources = "FontData|"
        Me.txtItemCount.Appearance = Appearance4
        resources.ApplyResources(Me.txtItemCount, "txtItemCount")
        Me.txtItemCount.Name = "txtItemCount"
        '
        'UltraLabel15
        '
        resources.ApplyResources(Appearance5, "Appearance5")
        resources.ApplyResources(Appearance5.FontData, "Appearance5.FontData")
        Appearance5.ForceApplyResources = "FontData|"
        Me.UltraLabel15.Appearance = Appearance5
        resources.ApplyResources(Me.UltraLabel15, "UltraLabel15")
        Me.UltraLabel15.Name = "UltraLabel15"
        '
        'btnRemoveItem
        '
        resources.ApplyResources(Me.btnRemoveItem, "btnRemoveItem")
        Me.btnRemoveItem.Name = "btnRemoveItem"
        '
        'btnAddItem
        '
        resources.ApplyResources(Me.btnAddItem, "btnAddItem")
        Me.btnAddItem.Name = "btnAddItem"
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.txtComment)
        Me.Panel5.Controls.Add(Me.UltraLabel13)
        resources.ApplyResources(Me.Panel5, "Panel5")
        Me.Panel5.Name = "Panel5"
        '
        'txtComment
        '
        Me.txtComment.AcceptsReturn = True
        resources.ApplyResources(Me.txtComment, "txtComment")
        Me.txtComment.Name = "txtComment"
        Me.txtComment.Scrollbars = System.Windows.Forms.ScrollBars.Vertical
        '
        'UltraLabel13
        '
        resources.ApplyResources(Appearance34, "Appearance34")
        resources.ApplyResources(Appearance34.FontData, "Appearance34.FontData")
        Appearance34.ForceApplyResources = "FontData|"
        Me.UltraLabel13.Appearance = Appearance34
        resources.ApplyResources(Me.UltraLabel13, "UltraLabel13")
        Me.UltraLabel13.Name = "UltraLabel13"
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.txtContactEmail)
        Me.Panel8.Controls.Add(Me.UltraLabel10)
        Me.Panel8.Controls.Add(Me.txtContactPhoneExt)
        Me.Panel8.Controls.Add(Me.UltraLabel9)
        Me.Panel8.Controls.Add(Me.txtContactPhone)
        Me.Panel8.Controls.Add(Me.UltraLabel8)
        Me.Panel8.Controls.Add(Me.txtContact)
        Me.Panel8.Controls.Add(Me.UltraLabel5)
        resources.ApplyResources(Me.Panel8, "Panel8")
        Me.Panel8.Name = "Panel8"
        '
        'txtContactEmail
        '
        resources.ApplyResources(Me.txtContactEmail, "txtContactEmail")
        Me.txtContactEmail.Name = "txtContactEmail"
        '
        'UltraLabel10
        '
        resources.ApplyResources(Appearance7, "Appearance7")
        resources.ApplyResources(Appearance7.FontData, "Appearance7.FontData")
        Appearance7.ForceApplyResources = "FontData|"
        Me.UltraLabel10.Appearance = Appearance7
        resources.ApplyResources(Me.UltraLabel10, "UltraLabel10")
        Me.UltraLabel10.Name = "UltraLabel10"
        '
        'txtContactPhoneExt
        '
        resources.ApplyResources(Me.txtContactPhoneExt, "txtContactPhoneExt")
        Me.txtContactPhoneExt.Name = "txtContactPhoneExt"
        '
        'UltraLabel9
        '
        resources.ApplyResources(Appearance6, "Appearance6")
        resources.ApplyResources(Appearance6.FontData, "Appearance6.FontData")
        Appearance6.ForceApplyResources = "FontData|"
        Me.UltraLabel9.Appearance = Appearance6
        resources.ApplyResources(Me.UltraLabel9, "UltraLabel9")
        Me.UltraLabel9.Name = "UltraLabel9"
        '
        'txtContactPhone
        '
        resources.ApplyResources(Me.txtContactPhone, "txtContactPhone")
        Me.txtContactPhone.Name = "txtContactPhone"
        '
        'UltraLabel8
        '
        resources.ApplyResources(Appearance1, "Appearance1")
        resources.ApplyResources(Appearance1.FontData, "Appearance1.FontData")
        Appearance1.ForceApplyResources = "FontData|"
        Me.UltraLabel8.Appearance = Appearance1
        resources.ApplyResources(Me.UltraLabel8, "UltraLabel8")
        Me.UltraLabel8.Name = "UltraLabel8"
        '
        'txtContact
        '
        resources.ApplyResources(Me.txtContact, "txtContact")
        Me.txtContact.Name = "txtContact"
        '
        'UltraLabel5
        '
        resources.ApplyResources(Appearance8, "Appearance8")
        resources.ApplyResources(Appearance8.FontData, "Appearance8.FontData")
        Appearance8.ForceApplyResources = "FontData|"
        Me.UltraLabel5.Appearance = Appearance8
        resources.ApplyResources(Me.UltraLabel5, "UltraLabel5")
        Me.UltraLabel5.Name = "UltraLabel5"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel10)
        resources.ApplyResources(Me.Panel2, "Panel2")
        Me.Panel2.Name = "Panel2"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.txtSupOrderNo)
        Me.Panel10.Controls.Add(Me.UltraLabel12)
        Me.Panel10.Controls.Add(Me.txtSupName)
        Me.Panel10.Controls.Add(Me.UltraLabel4)
        Me.Panel10.Controls.Add(Me.btnSelect)
        Me.Panel10.Controls.Add(Me.txtSupNo)
        Me.Panel10.Controls.Add(Me.UltraLabel6)
        resources.ApplyResources(Me.Panel10, "Panel10")
        Me.Panel10.Name = "Panel10"
        '
        'txtSupOrderNo
        '
        resources.ApplyResources(Me.txtSupOrderNo, "txtSupOrderNo")
        Me.txtSupOrderNo.Name = "txtSupOrderNo"
        '
        'UltraLabel12
        '
        resources.ApplyResources(Appearance10, "Appearance10")
        resources.ApplyResources(Appearance10.FontData, "Appearance10.FontData")
        Appearance10.ForceApplyResources = "FontData|"
        Me.UltraLabel12.Appearance = Appearance10
        resources.ApplyResources(Me.UltraLabel12, "UltraLabel12")
        Me.UltraLabel12.Name = "UltraLabel12"
        '
        'txtSupName
        '
        resources.ApplyResources(Me.txtSupName, "txtSupName")
        Me.txtSupName.Name = "txtSupName"
        '
        'UltraLabel4
        '
        resources.ApplyResources(Appearance9, "Appearance9")
        resources.ApplyResources(Appearance9.FontData, "Appearance9.FontData")
        Appearance9.ForceApplyResources = "FontData|"
        Me.UltraLabel4.Appearance = Appearance9
        resources.ApplyResources(Me.UltraLabel4, "UltraLabel4")
        Me.UltraLabel4.Name = "UltraLabel4"
        '
        'btnSelect
        '
        resources.ApplyResources(Me.btnSelect, "btnSelect")
        Me.btnSelect.Name = "btnSelect"
        '
        'txtSupNo
        '
        resources.ApplyResources(Me.txtSupNo, "txtSupNo")
        Me.txtSupNo.Name = "txtSupNo"
        Me.txtSupNo.ReadOnly = True
        '
        'UltraLabel6
        '
        resources.ApplyResources(Appearance15, "Appearance15")
        resources.ApplyResources(Appearance15.FontData, "Appearance15.FontData")
        Appearance15.ForceApplyResources = "FontData|"
        Me.UltraLabel6.Appearance = Appearance15
        resources.ApplyResources(Me.UltraLabel6, "UltraLabel6")
        Me.UltraLabel6.Name = "UltraLabel6"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.dtpReqDate)
        Me.Panel4.Controls.Add(Me.UltraLabel7)
        resources.ApplyResources(Me.Panel4, "Panel4")
        Me.Panel4.Name = "Panel4"
        '
        'dtpReqDate
        '
        resources.ApplyResources(Me.dtpReqDate, "dtpReqDate")
        Me.dtpReqDate.DateTime = New Date(2010, 12, 20, 0, 0, 0, 0)
        Me.dtpReqDate.MaskInput = "{LOC}yyyy/mm/dd"
        Me.dtpReqDate.Name = "dtpReqDate"
        Me.dtpReqDate.Value = New Date(2010, 12, 20, 0, 0, 0, 0)
        '
        'UltraLabel7
        '
        resources.ApplyResources(Appearance35, "Appearance35")
        resources.ApplyResources(Appearance35.FontData, "Appearance35.FontData")
        Appearance35.ForceApplyResources = "FontData|"
        Me.UltraLabel7.Appearance = Appearance35
        resources.ApplyResources(Me.UltraLabel7, "UltraLabel7")
        Me.UltraLabel7.Name = "UltraLabel7"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.UltraLabel3)
        Me.Panel9.Controls.Add(Me.txtUpdateName)
        Me.Panel9.Controls.Add(Me.UltraLabel2)
        Me.Panel9.Controls.Add(Me.txtUpdateDate)
        Me.Panel9.Controls.Add(Me.txtPosNo)
        Me.Panel9.Controls.Add(Me.UltraLabel1)
        resources.ApplyResources(Me.Panel9, "Panel9")
        Me.Panel9.Name = "Panel9"
        '
        'UltraLabel3
        '
        resources.ApplyResources(Appearance36, "Appearance36")
        resources.ApplyResources(Appearance36.FontData, "Appearance36.FontData")
        Appearance36.ForceApplyResources = "FontData|"
        Me.UltraLabel3.Appearance = Appearance36
        resources.ApplyResources(Me.UltraLabel3, "UltraLabel3")
        Me.UltraLabel3.Name = "UltraLabel3"
        '
        'txtUpdateName
        '
        resources.ApplyResources(Me.txtUpdateName, "txtUpdateName")
        Me.txtUpdateName.Name = "txtUpdateName"
        Me.txtUpdateName.ReadOnly = True
        '
        'UltraLabel2
        '
        resources.ApplyResources(Appearance37, "Appearance37")
        resources.ApplyResources(Appearance37.FontData, "Appearance37.FontData")
        Appearance37.ForceApplyResources = "FontData|"
        Me.UltraLabel2.Appearance = Appearance37
        resources.ApplyResources(Me.UltraLabel2, "UltraLabel2")
        Me.UltraLabel2.Name = "UltraLabel2"
        '
        'txtUpdateDate
        '
        resources.ApplyResources(Me.txtUpdateDate, "txtUpdateDate")
        Me.txtUpdateDate.Name = "txtUpdateDate"
        Me.txtUpdateDate.ReadOnly = True
        '
        'txtPosNo
        '
        resources.ApplyResources(Me.txtPosNo, "txtPosNo")
        Me.txtPosNo.Name = "txtPosNo"
        Me.txtPosNo.ReadOnly = True
        '
        'UltraLabel1
        '
        resources.ApplyResources(Appearance38, "Appearance38")
        resources.ApplyResources(Appearance38.FontData, "Appearance38.FontData")
        Appearance38.ForceApplyResources = "FontData|"
        Me.UltraLabel1.Appearance = Appearance38
        resources.ApplyResources(Me.UltraLabel1, "UltraLabel1")
        Me.UltraLabel1.Name = "UltraLabel1"
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.appointment_bbsTableAdapter = Nothing
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.companyTableAdapter = Nothing
        Me.TableAdapterManager1.Connection = Nothing
        Me.TableAdapterManager1.ord010_payment_newTableAdapter = Nothing
        Me.TableAdapterManager1.ord010_paymentTableAdapter = Nothing
        Me.TableAdapterManager1.ord020_itemsTableAdapter = Nothing
        Me.TableAdapterManager1.ord020_paymentTableAdapter = Nothing
        Me.TableAdapterManager1.ord020TableAdapter = Nothing
        Me.TableAdapterManager1.pos010_itemsTableAdapter = Nothing
        Me.TableAdapterManager1.pos010TableAdapter = Nothing
        Me.TableAdapterManager1.rec010_itemsTableAdapter = Nothing
        Me.TableAdapterManager1.rec010TableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = Clinic13.clinicDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'bwUpdate
        '
        '
        'bwLoadPosItems
        '
        '
        'frmPurchaseOrder
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me._frmPurchaseOrder_Toolbars_Dock_Area_Left)
        Me.Controls.Add(Me._frmPurchaseOrder_Toolbars_Dock_Area_Right)
        Me.Controls.Add(Me._frmPurchaseOrder_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me._frmPurchaseOrder_Toolbars_Dock_Area_Top)
        Me.Name = "frmPurchaseOrder"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.UltraDataSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraCalcManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.UltraPanel1.ClientArea.ResumeLayout(False)
        Me.UltraPanel1.ClientArea.PerformLayout()
        Me.UltraPanel1.ResumeLayout(False)
        CType(Me.TimeComboBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdPosItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        CType(Me.txtTotalPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtItemCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        CType(Me.txtComment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel8.ResumeLayout(False)
        CType(Me.txtContactEmail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtContactPhoneExt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtContactPhone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtContact, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel10.ResumeLayout(False)
        CType(Me.txtSupOrderNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSupName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSupNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        CType(Me.dtpReqDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel9.ResumeLayout(False)
        CType(Me.txtUpdateName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUpdateDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPosNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents UltraDataSource1 As Infragistics.Win.UltraWinDataSource.UltraDataSource
    Friend WithEvents UltraCalcManager1 As Infragistics.Win.UltraWinCalcManager.UltraCalcManager
    Friend WithEvents _frmPurchaseOrder_Toolbars_Dock_Area_Left As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmPurchaseOrder_Toolbars_Dock_Area_Right As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPurchaseOrder_Toolbars_Dock_Area_Top As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents _frmPurchaseOrder_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents UltraPanel1 As Infragistics.Win.Misc.UltraPanel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents txtSupName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnSelect As Infragistics.Win.Misc.UltraButton
    Friend WithEvents txtSupNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents dtpReqDate As Infragistics.Win.UltraWinEditors.UltraDateTimeEditor
    Friend WithEvents UltraLabel7 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtUpdateName As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtUpdateDate As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtPosNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents grdPosItems As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents txtTotalPrice As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents lblTotalPrice As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtItemCount As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel15 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btnRemoveItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnAddItem As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents txtComment As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents txtContactEmail As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel10 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtContactPhoneExt As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel9 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtContactPhone As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel8 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents txtContact As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents TimeComboBox1 As TimeComboBox
    Friend WithEvents TableAdapterManager1 As Clinic13.clinicDataSetTableAdapters.TableAdapterManager
    Friend WithEvents txtSupOrderNo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents bwUpdate As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwLoadPosItems As System.ComponentModel.BackgroundWorker
End Class
