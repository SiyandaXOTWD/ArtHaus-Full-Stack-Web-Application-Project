CREATE TABLE [dbo].[Bids]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(10,5), 
    [Auction_Id] INT NOT NULL, 
    [User_Id] INT NOT NULL, 
    [Bid_amount] DECIMAL(10, 2) NOT NULL, 
    [Bid_Time] DATETIME NOT NULL DEFAULT GetDate(),
	FOREIGN KEY(Auction_Id) REFERENCES Auction(Id),
	FOREIGN KEY(User_Id) REFERENCES Users(Id)
)
