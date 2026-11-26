DECLARE @master_no varchar(20)
DECLARE @pkey_root uniqueidentifier

DELETE FROM heal_detail WHERE heal_detail_no like 'S000001%'
DELETE FROM heal_item WHERE heal_item_no like 'S000001%'
DELETE FROM heal_master WHERE heal_no = 'S000001'

SET @pkey_root = (SELECT pkey_root FROM item_root WHERE item_name = '醫療')
SET @master_no = 'S01'
IF NOT EXISTS(SELECT * FROM heal_master WHERE heal_no = @master_no )
INSERT INTO heal_master 
(heal_no,item_name,root_name,pkey_root)
VALUES(@master_no, '整型手術','醫療',@pkey_root)

DELETE FROM heal_detail WHERE heal_item_no like @master_no + '%'
DELETE FROM heal_item WHERE heal_no = @master_no 

DECLARE @item_name varchar(20)
DECLARE @item_no varchar(10)

SET @item_name = '雙眼皮'
SET @item_no = '-1'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '眼袋'
SET @item_no = '-2'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '鼻子'
SET @item_no = '-3'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '酒窩'
SET @item_no = '-4'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '耳朵'
SET @item_no = '-5'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '下巴'
SET @item_no = '-6'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '縮唇'
SET @item_no = '-7'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '胸部'
SET @item_no = '-8'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '乳暈'
SET @item_no = '-9'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '臀部'
SET @item_no = '-10'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '腹部整形'
SET @item_no = '-11'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '陰道'
SET @item_no = '-12'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '陰唇'
SET @item_no = '-13'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '腿部'
SET @item_no = '-14'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '手術除痣'
SET @item_no = '-15'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )
SET @item_name = '疤痕'
SET @item_no = '-16'
INSERT INTO heal_item
(heal_item_no,heal_no,item_name)
VALUES(@master_no + @item_no ,@master_no, @item_name )	

SELECT * FROM heal_item WHERE heal_no = @master_no 


DECLARE @detail_no varchar(20)
SET @item_no = (SELECT heal_item_no FROM heal_item WHERE item_name='雙眼皮')
IF @item_no IS NOT NULL
BEGIN
	SET @detail_no = @item_no + '-1' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'訂針式雙眼皮',28000)
	
	SET @detail_no = @item_no + '-2' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'割雙眼皮',30000)
	
	SET @detail_no = @item_no + '-3' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'開眼頭',18000)
	
	SET @detail_no = @item_no + '-4' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'提眼臉肌',30000)
	
	SET @detail_no = @item_no + '-5' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'訂針式雙眼皮合併開眼頭手術',35000)
	
	SET @detail_no = @item_no + '-6' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'割雙眼皮合併開眼頭手術',45000)
END
SET @item_no = (SELECT heal_item_no FROM heal_item WHERE item_name='眼袋')
IF @item_no IS NOT NULL
BEGIN
	SET @detail_no = @item_no + '-1' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'內抽',25000)
	
	SET @detail_no = @item_no + '-2' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'外割',30000)
	
	SET @detail_no = @item_no + '-3' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'外割+淚溝重整',45000)
	
	SET @detail_no = @item_no + '-4' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'上下眼皮成形術',66000)
END
SET @item_no = (SELECT heal_item_no FROM heal_item WHERE item_name='鼻子')
IF @item_no IS NOT NULL
BEGIN
	SET @detail_no = @item_no + '-1' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'傳統鼻模',35000)
	
	SET @detail_no = @item_no + '-2' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'卡麥拉隆模',45000)
	
	SET @detail_no = @item_no + '-3' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'縮鼻翼',25000)
	
	SET @detail_no = @item_no + '-4' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'傳統鼻模+縮鼻翼',55000)
	
	SET @detail_no = @item_no + '-5' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'鼻頭重整',50000)
	
	SET @detail_no = @item_no + '-6' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'韓式二段隆鼻',70000)
END
SET @item_no = (SELECT heal_item_no FROM heal_item WHERE item_name='酒窩')
IF @item_no IS NOT NULL
BEGIN
	SET @detail_no = @item_no + '-1' 
	INSERT INTO heal_detail 
	(heal_detail_no,heal_item_no,detail_name,unit_price)
	VALUES(@detail_no , @item_no,'側邊', 15000)
END
SELECT * FROM heal_detail WHERE heal_item_no like @master_no + '%'
