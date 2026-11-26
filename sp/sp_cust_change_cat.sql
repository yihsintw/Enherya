USE clinic
GO

IF Object_ID('sp_cust_change_cat') IS NOT NULL
DROP PROC sp_cust_change_cat
GO

CREATE PROC sp_cust_change_cat
@cust_id varchar(30) = null
, @new_cat varchar(20) = null
, @new_cust_id varchar(30) out
AS
DECLARE @ERR nvarchar(4000)
DECLARE @old_cat varchar(20)
DECLARE @old_cat_name varchar(30)
DECLARE @new_cat_name varchar(30)
BEGIN
	SET XACT_ABORT ON
	BEGIN TRAN
	BEGIN TRY
		IF NOT EXISTS(SELECT 1 FROM customer WHERE cust_id =  @cust_id )
		BEGIN
			SET @ERR = '找不到目前客戶ID [' + ISNULL(@cust_id,'') + ']' 
			RAISERROR(@ERR ,16,1)
		END
		SELECT @old_cat = cat_code, @old_cat_name = cust_cat_name FROM customer WHERE cust_id =  @cust_id 
	
		IF NOT EXISTS(SELECT 1 FROM customer_category  WHERE cat_code = @new_cat)
		BEGIN
			SET @ERR = '找不到新的客戶類別 [' + ISNULL(@new_cat,'') + ']' 
			RAISERROR(@ERR ,16,1)
		END
		SET @new_cat_name = ISNULL((SELECT cust_cat_name FROM customer_category  WHERE cat_code = @new_cat),'') 
		
		IF @old_cat = @new_cat
		BEGIN
			SET @ERR = '新的客戶分類[' + @new_cat_name + ']與原本的分類[' + @old_cat_name + ']一樣'
			RAISERROR(@ERR ,16,1)
		END
		declare @aa varchar(30)
		exec sp_num_gen @new_cat,null,@new_cust_id out
		
		INSERT INTO customer 
		(cust_id,cat_code ,cust_cat_name,cust_name,phone_home,phone_work,phone_mobile,email,birthday,zip_code,address,national_id,referee,referee_cust_id,sex,init_treatment_date,height,weight,blood_type,med_allergic,allergic_medicines,serve_anxious_med,marital_status,children_boy,children_girl,insurance_type,pp_disability,pp_disability_expire,pp_veteran,pp_fu_insurance,remark,img_id,create_id,create_date,update_id,update_date,cust_alias,source_from,reason_absent,source_from_other,sleep_hour,sleep_status,mc_days,mc_last_date,bowel_movement,urinate,skin_disease1,skin_disease2,skin_disease3,skin_disease4,skin_disease5,health_disease1,health_disease2,health_disease3,health_disease4,health_disease5,health_disease6,health_status_other,improve_dehydrate,improve_wrinkle,improve_allergy,improve_pore,improve_acne,improve_pock,improve_nevus,improve_spot,improve_darkskin,improve_others)
		SELECT
		@new_cust_id as cust_id,@new_cat as cat_code,@new_cat_name as cust_cat_name,cust_name,phone_home,phone_work,phone_mobile,email,birthday,zip_code,address,national_id,referee,referee_cust_id,sex,init_treatment_date,height,weight,blood_type,med_allergic,allergic_medicines,serve_anxious_med,marital_status,children_boy,children_girl,insurance_type,pp_disability,pp_disability_expire,pp_veteran,pp_fu_insurance,remark,img_id,create_id,create_date,update_id,update_date,cust_alias,source_from,reason_absent,source_from_other,sleep_hour,sleep_status,mc_days,mc_last_date,bowel_movement,urinate,skin_disease1,skin_disease2,skin_disease3,skin_disease4,skin_disease5,health_disease1,health_disease2,health_disease3,health_disease4,health_disease5,health_disease6,health_status_other,improve_dehydrate,improve_wrinkle,improve_allergy,improve_pore,improve_acne,improve_pock,improve_nevus,improve_spot,improve_darkskin,improve_others
		FROM customer
		WHERE cust_id = @cust_id
		
		UPDATE ord010 
		SET cust_id = @new_cust_id 
		WHERE cust_id = @cust_id 
		
		UPDATE appointments 
		SET cust_id = @new_cust_id 
		WHERE cust_id = @cust_id 
		
		UPDATE customer_consult 
		SET cust_id = @new_cust_id 
		WHERE cust_id = @cust_id 
		
		UPDATE customer_images 
		SET cust_id = @new_cust_id 
		WHERE cust_id = @cust_id 
		
		UPDATE customer_consult 
		SET cust_id = @new_cust_id 
		WHERE cust_id = @cust_id 
		
		DELETE FROM customer 
		WHERE cust_id = @cust_id 
		
		COMMIT TRAN
	END TRY
	BEGIN CATCH
		ROLLBACK TRAN
		SET @ERR = N'錯誤訊息: ' + ERROR_MESSAGE()
		RAISERROR(@ERR ,16,1)			
	END CATCH
END
GO
DECLARE @new_cust_id varchar(30)
exec sp_cust_change_cat 'B0003','CUS', @new_cust_id out
SELECT @new_cust_id 
