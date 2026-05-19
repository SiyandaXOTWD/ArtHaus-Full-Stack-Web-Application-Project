SET IDENTITY_INSERT [dbo].[Listings] ON
INSERT INTO [dbo].[Listings] ([Id], [ArtworkId], [IsOriginal], [Price], [CurrentBid], [Quantity], [AuctionEndDate], [Status], [IsSold], [DateCreated]) VALUES (1, 245, 1, CAST(30000.00 AS Decimal(10, 2)), CAST(3000000.00 AS Decimal(10, 2)), 1, N'2025-09-30 01:21:00', N'Active', 0, N'2025-09-17 01:37:32')
INSERT INTO [dbo].[Listings] ([Id], [ArtworkId], [IsOriginal], [Price], [CurrentBid], [Quantity], [AuctionEndDate], [Status], [IsSold], [DateCreated]) VALUES (2, 250, 0, CAST(50000.00 AS Decimal(10, 2)), NULL, 0, NULL, N'Active', 0, N'2025-09-17 01:45:17')
INSERT INTO [dbo].[Listings] ([Id], [ArtworkId], [IsOriginal], [Price], [CurrentBid], [Quantity], [AuctionEndDate], [Status], [IsSold], [DateCreated]) VALUES (3, 255, 0, CAST(9999.00 AS Decimal(10, 2)), NULL, 7, NULL, N'Active', 0, N'2025-09-20 17:57:27')
INSERT INTO [dbo].[Listings] ([Id], [ArtworkId], [IsOriginal], [Price], [CurrentBid], [Quantity], [AuctionEndDate], [Status], [IsSold], [DateCreated]) VALUES (4, 260, 0, CAST(9999.00 AS Decimal(10, 2)), NULL, 10, NULL, N'Active', 0, N'2025-09-20 17:59:16')
INSERT INTO [dbo].[Listings] ([Id], [ArtworkId], [IsOriginal], [Price], [CurrentBid], [Quantity], [AuctionEndDate], [Status], [IsSold], [DateCreated]) VALUES (5, 285, 1, CAST(3255.00 AS Decimal(10, 2)), NULL, 1, N'2025-09-25 13:18:00', N'Active', 0, N'2025-09-23 13:20:11')
INSERT INTO [dbo].[Listings] ([Id], [ArtworkId], [IsOriginal], [Price], [CurrentBid], [Quantity], [AuctionEndDate], [Status], [IsSold], [DateCreated]) VALUES (6, 290, 0, CAST(2154.00 AS Decimal(10, 2)), NULL, 3, NULL, N'Active', 0, N'2025-09-23 13:27:32')
SET IDENTITY_INSERT [dbo].[Listings] OFF

-- Insert listings for each artwork with randomized IsOriginal values and auction logic
INSERT INTO [dbo].[Listings] ([ArtworkId], [IsOriginal], [Price], [CurrentBid], [Quantity], [AuctionEndDate], [Status], [IsSold], [DateCreated])
VALUES 
-- Existing artworks (IDs 245-260)
(245, 1, 3255.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(250, 1, 3200.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(255, 1, 2696.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(260, 0, 2696.00, NULL, 3, NULL, 'Active', 0, GETDATE()),

-- New artworks (IDs 285-595) with randomized IsOriginal and auction logic
(285, 1, 3255.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(290, 0, 2154.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(310, 0, 3199.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(350, 0, 3797.00, NULL, 2, NULL, 'Active', 0, GETDATE()),
(355, 1, 3255.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(360, 0, 2218.00, NULL, 2, NULL, 'Active', 0, GETDATE()),
(365, 1, 1400.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(370, 1, 3735.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(375, 0, 1469.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(380, 0, 1459.00, NULL, 2, NULL, 'Active', 0, GETDATE()),
(385, 0, 2154.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(390, 1, 3200.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(395, 1, 3869.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(400, 0, 3848.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(405, 0, 2527.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(410, 1, 2919.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(415, 0, 2415.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(420, 0, 3085.00, NULL, 2, NULL, 'Active', 0, GETDATE()),
(425, 0, 1562.00, NULL, 2, NULL, 'Active', 0, GETDATE()),
(430, 1, 1954.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(435, 0, 1639.00, NULL, 2, NULL, 'Active', 0, GETDATE()),
(440, 1, 1403.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(445, 1, 3101.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(450, 0, 1103.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(455, 1, 2496.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(460, 0, 1098.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(465, 0, 1956.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(470, 1, 2704.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(475, 0, 1160.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(480, 1, 3277.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(485, 1, 3485.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(490, 1, 2158.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(495, 0, 1586.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(500, 0, 3199.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(505, 0, 2696.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(510, 1, 1627.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(515, 0, 2443.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(520, 1, 2445.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(525, 1, 1253.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(530, 0, 3557.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(535, 0, 2919.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(540, 0, 1337.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(545, 0, 3797.00, NULL, 2, NULL, 'Active', 0, GETDATE()),
(550, 1, 2693.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(555, 0, 2799.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(560, 1, 2648.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(565, 0, 2884.00, NULL, 1, NULL, 'Active', 0, GETDATE()),
(570, 1, 3961.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(575, 1, 1877.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(580, 1, 2603.00, NULL, 3, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(585, 1, 1397.00, NULL, 1, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE()),
(590, 0, 2300.00, NULL, 3, NULL, 'Active', 0, GETDATE()),
(595, 1, 2045.00, NULL, 2, DATEADD(day, 30, GETDATE()), 'Active', 0, GETDATE());
