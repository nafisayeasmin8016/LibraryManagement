CREATE PROCEDURE SP_CRUD_BOOK
@REC_TYPE VARCHAR(50)=NULL,
@BookId UNIQUEIDENTIFIER=NULL,
@BookTitle VARCHAR(50)=NULL,
@BookAuthor VARCHAR(50)=NULL,
@BookCategory VARCHAR(50)=NULL,
@TotalCopy INT=0,
@AvailableCopies INT=0

AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION
			IF(@REC_TYPE='INSERT')
				BEGIN
					INSERT INTO Books WITH(UPDLOCK, HOLDLOCK)
					(BookId,BookTitle,BookAuthor,BookCategory,TotalCopy,AvailableCopies)
					VALUES (@BookId,@BookTitle,@BookAuthor,@BookCategory,@TotalCopy, @AvailableCopies);
				END
			ELSE IF(@REC_TYPE='UPDATE')
				BEGIN 
					UPDATE Books WITH(UPDLOCK, HOLDLOCK)
					SET BookTitle=@BookTitle,BookAuthor=@BookAuthor,BookCategory=@BookCategory,TotalCopy=@TotalCopy,AvailableCopies=@AvailableCopies
					WHERE BookId=@BookId;
				END
			ELSE IF(@REC_TYPE='DELETE')
				BEGIN
					DELETE FROM Books WHERE BookId=@BookId;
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