USE [clinic]
GO

/****** Object:  Table [dbo].[therapy_prodcost_cat]    Script Date: 03/07/2012 05:12:20 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO
IF OBJECT_ID('therapy_prodcost_cat') IS NOT NULL
DROP TABLE [dbo].[therapy_prodcost_cat]
GO
CREATE TABLE [dbo].[therapy_prodcost_cat](
	[pkey_sub_cat] [uniqueidentifier] NOT NULL,
	[create_id] [varchar](30) NULL,
	[create_date] [datetime] NULL,
 CONSTRAINT [PK_therapy_prodcost_cat_1] PRIMARY KEY CLUSTERED 
(
	[pkey_sub_cat] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO





