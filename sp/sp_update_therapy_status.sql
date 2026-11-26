use clinic 
go

if object_id('sp_update_therapy_status') is not null
drop proc sp_update_therapy_status
go

create proc sp_update_therapy_status
as
declare @order_num varchar(30)
declare @ckey uniqueidentifier
declare @heal_detail_no varchar(30)
declare @orditem_pkey uniqueidentifier
declare @log_type varchar(10)
declare @is_closed bit
declare @therapy_status varchar(10)
begin
	declare ord_cur cursor FOR
	select ord.order_num, itm.pkey , itm.heal_detail_no  
	, itm.ckey, itm.is_closed
	from ord010_items itm
	join ord010 ord on ord.pkey = itm.ord_pkey 
	where itm.therapy_status is null
	
	open  ord_cur
	fetch next from ord_cur
	into @order_num, @orditem_pkey, @heal_detail_no, @ckey, @is_closed
	
	while @@fetch_status = 0
	BEGIN
		IF @ckey IS NULL
		BEGIN
			SELECT @log_type = mst.log_type  
			from heal_detail dtl
			JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no 
			JOIN heal_master mst On mst.heal_no = hitm.heal_no 
			WHERE dtl.heal_detail_no = @heal_detail_no 
			
			IF ISNULL(@is_closed,0) = 1
			BEGIN
				set @therapy_status = 'TC'
			END
			else
			begin
				if not exists(select * from appointments where orditem_pkey = @orditem_pkey )
				begin
					set @therapy_status = 'TU'
					--select * from sys_therapy_status
				end
				else
				begin
					if exists(select * from appointments where orditem_pkey = @orditem_pkey and ISNULL(SignIn,0)=0)
					begin
						set @therapy_status = 'TA'
					end
					else if exists(select * from appointments where orditem_pkey = @orditem_pkey)
					and not exists(select * from appointments where orditem_pkey = @orditem_pkey and isnull(signin,0)=0)
					begin
						
						IF @log_type = 'L'
						BEGIN
							if exists(select * from therapy_laser_items where laser_pkey = @orditem_pkey and isnull(is_complete,0) = 0 )
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TP'
							end
						END
						ELSE IF @log_type = 'N'
						BEGIN
							if exists(select * from therapy_niddle_items where niddle_pkey = @orditem_pkey and isnull(is_complete,0) = 0 )
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TP'
							end
						END
						ELSE IF @log_type = 'M'
						BEGIN
							if exists(select * from therapy_micro_items where micro_pkey = @orditem_pkey and isnull(is_complete,0) = 0 )
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TP'
							end
						END
						ELSE IF @log_type = 'D' OR @log_type = 'O'
						BEGIN
							if ISNULL(@is_closed,0) = 0
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TC'
							end
						END
						
					end
					else if exists(select * from appointments where orditem_pkey = @orditem_pkey)
					and exists(select * from appointments where orditem_pkey = @orditem_pkey and isnull(signin,0)=0)
					begin
						set @therapy_status = 'TA'
					end
					else
					begin
						set @therapy_status = 'TP'
					end
				end
			end
		END
		ELSE
		BEGIN
			SELECT @log_type = mst.log_type  
			from heal_master mst
			WHERE mst.heal_no = @heal_detail_no 
			
			IF ISNULL(@is_closed,0) = 1
			BEGIN
				set @therapy_status = 'TC'
			END
			else
			begin
				if not exists(select * from appointments where orditem_pkey = @orditem_pkey )
				begin
					set @therapy_status = 'TU'
					--select * from sys_therapy_status
				end
				else
				begin
					if exists(select * from appointments where orditem_pkey = @orditem_pkey and ISNULL(SignIn,0)=0)
					begin
						set @therapy_status = 'TA'
					end
					else if exists(select * from appointments where orditem_pkey = @orditem_pkey)
					and not exists(select * from appointments where orditem_pkey = @orditem_pkey and isnull(signin,0)=0)
					begin
						
						IF @log_type = 'L'
						BEGIN
							if exists(select * from therapy_laser_items where laser_pkey = @orditem_pkey and isnull(is_complete,0) = 0 )
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TP'
							end
						END
						ELSE IF @log_type = 'N'
						BEGIN
							if exists(select * from therapy_niddle_items where niddle_pkey = @orditem_pkey and isnull(is_complete,0) = 0 )
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TP'
							end
						END
						ELSE IF @log_type = 'M'
						BEGIN
							if exists(select * from therapy_micro_items where micro_pkey = @orditem_pkey and isnull(is_complete,0) = 0 )
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TP'
							end
						END
						ELSE IF @log_type = 'D' OR @log_type = 'O'
						BEGIN
							if ISNULL(@is_closed,0) = 0
							begin
								set @therapy_status = 'AC'
							end
							else
							begin
								set @therapy_status = 'TC'
							end
						END
						
					end
					else if exists(select * from appointments where orditem_pkey = @orditem_pkey)
					and exists(select * from appointments where orditem_pkey = @orditem_pkey and isnull(signin,0)=0)
					begin
						set @therapy_status = 'TA'
					end
					else
					begin
						set @therapy_status = 'TP'
					end
				end
			end
		END
		
		update ord010_items 
		set therapy_status = @therapy_status 
		where pkey = @orditem_pkey 
		and therapy_status is null
				
		fetch next from ord_cur
		into @order_num, @orditem_pkey, @heal_detail_no, @ckey, @is_closed
	END
	
	
	close ord_cur
	deallocate ord_cur
end
go

sp_update_therapy_status
