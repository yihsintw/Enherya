USE clinic
GO

IF Object_ID('CheckVacantOperateRoom') IS NOT NULL
DROP PROC CheckVacantOperateRoom
GO

IF Object_ID('sp_CheckVacantOperateRoom') IS NOT NULL
DROP PROC sp_CheckVacantOperateRoom
GO


CREATE PROC sp_CheckVacantOperateRoom
@pkey_app uniqueidentifier
,@facility_id int
,@startDateTime datetime
,@endDateTime datetime
aS
DECLARE @dte date
BEGIN
SET @dte = convert(date,@startDateTime)

SELECT * FROM appointments 
WHERE facility_id = @facility_id 
AND (@pkey_app IS NULL OR pkey <> @pkey_app)
AND CONVERT(date,StartDateTime) = @dte
AND (
(StartDateTime >= @startDateTime AND StartDateTime < @EndDateTime)
OR (EndDateTime > @startDateTime AND EndDateTime <= @endDateTime)
OR (@startDateTime >= StartDateTime  AND @endDateTime < EndDateTime)
OR (@endDateTime > StartDateTime AND @endDateTime <= EndDateTime)
)
END
GO

exec sp_CheckVacantOperateRoom  '48F291EA-E414-4C30-9149-B688B971FDD5', 2, '2011/11/22 8:15', '2011/11/22 8:15'
