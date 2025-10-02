CREATE TABLE [dbo].[ProductNameList]
(
	[Id] INT IDENTITY(1,1) PRIMARY KEY, 
    [Name] VARCHAR(50) NULL, 
    [TypeId] INT NULL, 
    CONSTRAINT [FK_ProductNameList_ProductTypeList_Id] FOREIGN KEY ([TypeId]) REFERENCES [ProductTypeList]([Id])
)
