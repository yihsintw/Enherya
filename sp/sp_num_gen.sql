USE clinic
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
IF OBJECT_ID('sp_num_gen') IS NOT NULL
DROP PROC sp_num_gen
GO 
CREATE PROCEDURE sp_num_gen 
	@num_type varchar(20)
AS
DECLARE @len int
DECLARE @next_num  varchar(20)
DECLARE @num_format varchar(20)
DECLARE @retVal varchar(20)
DECLARE @err nvarchar(255)
DECLARE @prefix varchar(20)
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY
		SELECT @next_num=next_num,@num_format = num_format FROM num_gen WHERE num_type = @num_type 
		IF @next_num IS NULL
		BEGIN
			SET @err = '無此編號類型-' + @num_type
			RAISERROR(@err,16,1)
		END
		SET @len = LEN(@num_format)
		SET @prefix = REPLACE(@num_format, '0','')
		
		SET @retVal = @prefix + REPLICATE('0',@len - LEN(@prefix)-LEN(CONVERT(varchar,@next_num))) + CONVERT(varchar,@next_num) 
		
		UPDATE num_gen
		SET next_num = next_num + 1 
		WHERE num_type = @num_type 
		SELECT @retVal AS Next_Num
	END TRY
	BEGIN CATCH
		SELECT @ERR = ' MSG:' +ERROR_MESSAGE()
		RAISERROR(@ERR,16,1)
	END CATCH
END
GO
exec sp_num_gen 'ORD'