CREATE PROCEDURE SP_CRUD_MEMBERSHIP
@REC_TYPE VARCHAR(50)=NULL,
@MemberId UNIQUEIDENTIFIER=NULL,
@MemberName VARCHAR(50)=NULL,
@MemberAadharNo BIGINT =NULL,
@MemberEmail VARCHAR(50)=NULL,
@MemberPhoneNo BIGINT=NULL,
@MemberDOB DATE=NULL,
@MemberAddress VARCHAR(1000)=NULL,
@MemberDOJ DATE=NULL,
@MemberDueFine INT=0

AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION
			IF(@REC_TYPE='INSERT')
				BEGIN
					INSERT INTO Membership WITH(UPDLOCK, HOLDLOCK)
					(MemberId,MemberName,MemberAadharNo,MemberEmail,MemberPhoneNo,MemberDOB,MemberAddress,MemberDOJ,MemberDueFine )
					VALUES (@MemberId,@MemberName,@MemberAadharNo,@MemberEmail,@MemberPhoneNo,@MemberDOB,@MemberAddress,@MemberDOJ,
					@MemberDueFine );
				END
			ELSE IF(@REC_TYPE='UPDATE')
				BEGIN
					UPDATE Membership WITH(UPDLOCK, HOLDLOCK)
					SET MemberName=@MemberName, MemberAadharNo=@MemberAadharNo,MemberEmail=@MemberEmail,MemberPhoneNo=@MemberPhoneNo,
					MemberDOB=@MemberDOB,MemberAddress=@MemberAddress,MemberDueFine=@MemberDueFine
					WHERE MemberId=@MemberId;
				END
			ELSE IF(@REC_TYPE='DELETE')
				BEGIN
					DELETE FROM Membership WHERE MemberId=@MemberId;
				END
			IF @@TRANCOUNT>0
				BEGIN
					COMMIT TRANSACTION;
				END
		END TRY
		BEGIN CATCH
			IF @@ERROR<>0
				BEGIN
			ROLLBACK TRANSACTION;
			INSERT INTO tblErrorMessage(spName,errorMessage,systemDate)
			VALUES (ERROR_PROCEDURE(),ERROR_MESSAGE(),GETDATE());
		END
	END CATCH
END