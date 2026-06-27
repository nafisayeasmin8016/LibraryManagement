CREATE PROCEDURE SP_CRUD_ISSUEBOOK
@REC_TYPE VARCHAR(50)=NULL,
@IssueId UNIQUEIDENTIFIER=NULL,
@BookId UNIQUEIDENTIFIER=NULL,
@MemberId UNIQUEIDENTIFIER=NULL,
@IssueDate DATE=NULL,
@ReturnDate DATE=NULL,
@Status VARCHAR(50)=NULL,
@LateFine INT=0

AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION
			IF(@REC_TYPE='INSERT')
				BEGIN
					INSERT INTO IssueBooks WITH(UPDLOCK, HOLDLOCK)
					(IssueId,BookId,MemberId,IssueDate,ReturnDate,Status, LateFine)
					VALUES (@IssueId,@BookId,@MemberId,@IssueDate,@ReturnDate,@Status,@LateFine);
				END
			ELSE IF(@REC_TYPE='UPDATE')
				BEGIN 
					UPDATE IssueBooks WITH(UPDLOCK, HOLDLOCK)
					SET BookId=@BookId,MemberId=@MemberId,IssueDate=@IssueDate,ReturnDate=@ReturnDate,Status=@Status,LateFine=@LateFine
					WHERE IssueId=@IssueId;
				END
			ELSE IF(@REC_TYPE='DELETE')
				BEGIN
					DELETE FROM IssueBooks WHERE IssueId=@IssueId;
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