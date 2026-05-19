using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using HashPass;

namespace ArtHaus
{
    public class Service1 : IService1
    {
        DataClasses1DataContext db = new DataClasses1DataContext();

        //ARTWORK & LISTING FUNCTIONS

        // GET ALL ARTWORKS (For Gallery/Home Page)
        public List<Artwork> GetArtworks()
        {
            if (db == null)
                throw new InvalidOperationException("Database context is not initialized");

            if (db.Artworks == null)
                throw new InvalidOperationException("Artworks DbSet is not initialized");

            try
            {
                // First, get the available artwork IDs
                var availableArtworkIds = (from l in db.Listings
                                           where l.Status == "Active"
                                           && ((!l.IsOriginal && l.Quantity > 0) ||
                                               (l.IsOriginal && l.AuctionEndDate > DateTime.Now))
                                           select l.ArtworkId).Distinct().ToList();

                // Now query artworks using the IDs
                var art = (from a in db.Artworks
                           where availableArtworkIds.Contains(a.Id)
                           select a).ToList(); 

                List<Artwork> artworks = new List<Artwork>();
                foreach (var a in art)
                {
                    artworks.Add(new Artwork()
                    {
                        Id = a.Id,
                        ArtistId = a.ArtistId,
                        Title = a.Title,
                        Desciption = a.Desciption ,
                        ImageURL = a.ImageURL ,
                        Category = a.Category 
                    });
                }

                return artworks;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                Console.WriteLine($"Error in GetArtworks: {ex.Message}");
                return new List<Artwork>();
            }
        }

        // GET ARTWORK BY ID (For Artwork Details Page)
        public Artwork GetArtById(int artId)
        {
            var hasListing = (from l in db.Listings
                                    where l.ArtworkId == artId
                                    && ((l.IsOriginal == false && l.Quantity > 0) ||
                                        (l.IsOriginal == true && l.AuctionEndDate > DateTime.Now))
                                    select l).Any();

            if (!hasListing) return null;

            var tempArt = (from a in db.Artworks
                    where a.Id == artId
                    select a).FirstOrDefault();
            if (tempArt != null)
            {
                Artwork art = new Artwork
                {
                    Id = tempArt.Id,
                    ArtistId = tempArt.ArtistId,
                    Title = tempArt.Title,
                    Desciption = tempArt.Desciption,
                    ImageURL = tempArt.ImageURL,
                    Category = tempArt.Category

                };
                return art;
            }
            else
            {
                return null;
            }
        }

        // GET ALL LISTINGS FOR AN ARTWORK (For Artwork Details Page)
        public List<Listing> GetListingsByArtwork(int artworkId)
        {
            var tempList = (from l in db.Listings
                    where l.ArtworkId == artworkId && l.Status == "Active"
                    select l);
            List<Listing> listings = new List<Listing>();
            if (tempList != null)
            {
                foreach (var l in tempList)
                {
                    listings.Add(new Listing
                    {
                        Id = l.Id,
                        ArtworkId = l.ArtworkId,
                        IsOriginal = l.IsOriginal,
                        Price = l.Price,
                        CurrentBid = l.CurrentBid,
                        Quantity = l.Quantity,
                        AuctionEndDate = l.AuctionEndDate,
                        Status = l.Status,
                        IsSold = l.IsSold,
                        DateCreated = l.DateCreated
                    });
                }
                return listings;
            }
            else
            {
                return null;
            }
        }

        // GET AUCTION LISTINGS (For Auctions Page)
        public List<Listing> GetAuctionListings()
        {
            var tempList = (from l in db.Listings
                    where l.IsOriginal == true
                    && l.Status == "Active"
                    && l.AuctionEndDate > DateTime.Now
                    && l.IsSold == false
                    select l);

            List<Listing> listings = new List<Listing>();
            if (tempList != null)
            {
                foreach (var l in tempList)
                {
                    listings.Add(new Listing
                    {
                        Id = l.Id,
                        ArtworkId = l.ArtworkId,
                        IsOriginal = l.IsOriginal,
                        Price = l.Price,
                        CurrentBid = l.CurrentBid,
                        Quantity = l.Quantity,
                        AuctionEndDate = l.AuctionEndDate,
                        Status = l.Status,
                        IsSold = l.IsSold,
                        DateCreated = l.DateCreated
                    });
                }
                return listings;
            }else
            {
                return null;
            }

        }

        // GET FIXED PRICE LISTINGS (For Shop Page)
        public List<Listing> GetFixedPriceListings()
        {
            //return a list of Listings(for replicas) that appear on the shop page
            var tempList = (from l in db.Listings
                    where l.IsOriginal == false
                    && l.Status == "Active"
                    && l.Quantity > 0
                    && l.IsSold == false
                    select l);

            List<Listing> listings = new List<Listing>();
            if (tempList != null)
            {
                foreach (var l in tempList)
                {
                    listings.Add(new Listing
                    {
                        Id = l.Id,
                        ArtworkId = l.ArtworkId,
                        IsOriginal = l.IsOriginal,
                        Price = l.Price,
                        CurrentBid = l.CurrentBid,
                        Quantity = l.Quantity,
                        AuctionEndDate = l.AuctionEndDate,
                        Status = l.Status,
                        IsSold = l.IsSold,
                        DateCreated = l.DateCreated
                    });
                }
                return listings;
            }else
            {
                return null;
            }
        }

        // GET LISTING BY ID (For Cart & Details)
        public Listing GetListingById(int listingId)
        {
            var tempList = (from l in db.Listings
                    where l.Id == listingId
                    select l).FirstOrDefault();
            if (tempList != null)
            {
                Listing listing = new Listing
                {
                    Id= tempList.Id,
                    ArtworkId = tempList.ArtworkId,
                    IsOriginal = tempList.IsOriginal,
                    Price = tempList.Price,
                    Quantity = tempList.Quantity,
                    AuctionEndDate = tempList.AuctionEndDate,
                    IsSold = tempList.IsSold,
                    DateCreated = tempList.DateCreated,
                    Status = tempList.Status,
                };
                return listing;
            }else
            {
                return null;
            }
        }

        // ADD ARTWORK AND LISTING (For Artist Upload Page)
        public bool AddArt(string title, string description, decimal price, string pic, string category, string userEmail, bool isOriginal, int quantity, DateTime? auctionEndDate)
        {
            try
            {
                var artistUser = (from u in db.Users
                                  where u.Email.Equals(userEmail) && u.Type == "Artist"
                                  select u).FirstOrDefault();
                if (artistUser == null) return false;

                // 1. Create Artwork
                var artwork = new Artwork()
                {
                    Title = title,
                    Desciption = description,
                    ImageURL = pic,
                    Category = category,
                    ArtistId = artistUser.Id
                };
                db.Artworks.InsertOnSubmit(artwork);
                db.SubmitChanges();

                // 2. Create Listing
                var listing = new Listing()
                {
                    ArtworkId = artwork.Id,
                    IsOriginal = isOriginal,
                    Price = price,
                    Quantity = isOriginal ? 1 : quantity,
                    AuctionEndDate = isOriginal ? auctionEndDate : null,
                    IsSold = false,
                    DateCreated = DateTime.Now,
                    Status = "Draft"
                };
                db.Listings.InsertOnSubmit(listing);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex) {
                ex.GetBaseException();
                return false; 
            }
        }

        // BIDDING FUNCTIONS

        // PLACE A BID (On Auction Details Page)
        public bool PlaceBid(int listingId, int userId, decimal bidAmount)
        {
            try
            {
                var listing = (from l in db.Listings
                               where l.Id == listingId
                               select l).FirstOrDefault();

                if (listing == null || !listing.IsOriginal || listing.IsSold || listing.AuctionEndDate <= DateTime.Now || listing.Status != "Active")
                    return false;

                if (bidAmount <= listing.CurrentBid || bidAmount <= listing.Price)
                    return false;

                var bid = new Bid()
                {
                    ListingId = listingId,
                    UserId = userId,
                    BidAmount = bidAmount,
                    BidTime = DateTime.Now
                };
                db.Bids.InsertOnSubmit(bid);
                listing.CurrentBid = bidAmount;
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex) {
                ex.GetBaseException();
                return false;
            }
        }

        // GET BIDS FOR A LISTING {On Auction Details Page}
        public List<Bid> GetBidsForListing(int listingId)
        {
            //return a list of bids that are sorted from the highest to lowest bids for an auction details page 
            var tempBids = (from b in db.Bids
                    where b.ListingId == listingId
                    orderby b.BidAmount descending
                    select b);
            List<Bid> bids = new List<Bid>();
            foreach (var b in tempBids)
            {
                bids.Add(new Bid
                {
                    Id = b.Id,
                    ListingId = b.ListingId,
                    UserId = b.UserId,
                    BidAmount = b.BidAmount,
                    BidTime = b.BidTime

                });
            }
            return bids != null ? bids:null ;
        }

        // USER & AUTH FUNCTIONS

        // REGISTER USER {On Registration Page}
        public bool Register(User user)
        {
            try
            {
                string hashedPass = Secrecy.HashPassword(user.Password);

                var newUser = new User()
                {
                    firstName = user.firstName,
                    lastName = user.lastName,
                    Email = user.Email,
                    Password = hashedPass,
                    PhoneNumber = user.PhoneNumber,
                    Type = user.Type,
                };

                
                db.Users.InsertOnSubmit(newUser);
                db.SubmitChanges();

               if (user.Type == "Artist") 
                {
                    // Call BecomeArtist with the newly generated UserId
                    bool artistSuccess = ApplyToBecomeArtist(newUser.Id, "known for dynamic African art.","Not Available");
                    newUser.Type = "Artist";
                     db.SubmitChanges();
                }

                return true; // Registration was successful
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        // LOGIN USER (On Login Page)
        public User Login(string email, string password)
        {
            
            string hashedPassword = Secrecy.HashPassword(password);
            var tempUser = (from u in db.Users
                        where u.Email.Equals(email)
                        && u.Password.Equals(hashedPassword)
                        select u).FirstOrDefault();
            User user = new User
            {
                Id = tempUser.Id,
                firstName = tempUser.firstName,
                lastName = tempUser.lastName,
                Email = tempUser.Email,
                Password = tempUser.Password,
                PhoneNumber = tempUser.PhoneNumber,
                Type = tempUser.Type
            };
            return user != null ? user : null;
        }

        // GET USER BY ID (For Profile Page)
        public User GetUserById(int userId)
        {
            var tempUser = (from u in db.Users
                    where u.Id == userId
                    select u).FirstOrDefault();
            if (tempUser != null)
            {
                User user = new User
                {
                    Id = tempUser.Id,
                    firstName = tempUser.firstName,
                    lastName = tempUser.lastName,
                    Email = tempUser.Email,
                    Password = tempUser.Password,
                    PhoneNumber = tempUser.PhoneNumber,
                    Type = tempUser.Type
                };

                return user;
            } else
            {
                return null;
            }
        }

        // GET ARTIST BY USER ID (For Profile Page)
        public Artist GetArtistByUserId(int userId)
        {
            var tempArtist = (from a in db.Artists
                    where a.Id == userId
                    select a).FirstOrDefault();
            if (tempArtist != null)
            {
                Artist artist = new Artist
                {
                    Id = tempArtist.Id,
                    Bio = tempArtist.Bio,
                    IsVerified = tempArtist.IsVerified,
                    Socials = tempArtist.Socials
                };
                return artist;
            }else
            {
                return null;
            }
        }
        
        // CREATE A NEW ARTIST (for registering artist that are already users)
        public bool BecomeArtist(int userId, string bio, string websiteUrl)
        {
            try
            {
                // 1. Check the user exists and is of type 'Artist'
                var user = (from u in db.Users
                            where u.Id == userId && u.Type == "Artist"
                            select u).FirstOrDefault();

                if (user == null) return false;

                // 2. Create the artist profile, using the UserId as the ArtistId
                var artist = new Artist()
                {
                    Id = userId, 
                    Bio = bio,
                    Socials = websiteUrl,
                    IsVerified = false // Initially not verified
                };

                db.Artists.InsertOnSubmit(artist);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }


        // ==================== CART FUNCTIONS ====================

        // ADD ITEM TO CART (On Artwork Details Page - "Add to Cart" button)
        public bool addCartItem(int cartId, int listingId, int cQuantity)
        {
            try
            {
                var itm = new CartItem()
                {
                    CartId = cartId,
                    ListingId = listingId,
                    Quantity = cQuantity,
                    DateAdded = DateTime.Now
                };
                db.CartItems.InsertOnSubmit(itm);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex) {
                ex.GetBaseException();
                return false; 
            }
        }

        // UPDATE ITEM QUANTITY IN CART
        public bool QuantityUpdate(int listingId, int quantity)
        {
            var itm = (from i in db.CartItems
                       where i.ListingId == listingId
                       select i).FirstOrDefault();
            if (itm != null)
            {
                itm.Quantity = quantity;
                try { db.SubmitChanges(); return true; }
                catch (Exception ex) {
                    ex.GetBaseException();
                    return false; 
                }
            }
            return false;
        }

        // GET CART ITEM (For Cart Page)
        public CartItem getCartItem(int listingId)
        {
            var tempItem = (from c in db.CartItems
                    where c.ListingId == listingId
                    select c).FirstOrDefault();
            if (tempItem!=null) {
                CartItem cartItem = new CartItem
                {
                    CartId = tempItem.CartId,
                    ListingId = tempItem.ListingId,
                    Quantity = tempItem.Quantity,
                    DateAdded = tempItem.DateAdded
                };
                return cartItem;
            }
            else
            {
                return null;
            }
        }

        // CREATE CART (On Login)
        public bool CreateCart(int uId)
        {
            try
            {
                var cart = new Cart()
                {
                    UserId = uId,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now
                };
                db.Carts.InsertOnSubmit(cart);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex) {
                ex.GetBaseException();
                return false; }
        }

        // GET USER'S CART (For Cart Page)
        public Cart getCart(int uID)
        {
            var tempCart =(from c in db.Carts
                    where c.UserId == uID
                    select c).FirstOrDefault();
            if (tempCart!=null) {
                Cart cart = new Cart
                {
                    CartId = tempCart.CartId,
                    CreatedDate = tempCart.CreatedDate,
                    UpdatedDate = tempCart.UpdatedDate,
                    UserId = tempCart.UserId
                };
                return cart;
            }
            else
            {
                return null;
            }
        }

        // GET ALL ITEMS IN CART (For Cart Page)
        public List<CartItem> getItems(int cartId)
        {
            var tempItem = (from c in db.CartItems
                    where c.CartId == cartId
                    select c);
            List<CartItem> items = new List<CartItem>();
            if (tempItem != null)
            {
                foreach (var ci in tempItem)
                {
                    items.Add(new CartItem
                    {
                        CartId = ci.CartId,
                        ListingId = ci.ListingId,
                        Quantity = ci.Quantity,
                        DateAdded = ci.DateAdded

                    });
                }
                return items;
            }
            else
            {
                return null;
            };
        }

        // ADD ARTWORK ONLY (For creating a draft)
        public int AddArtwork(string title, string description, string pic, string cat, int artistId)
        {
            try
            {
                var artwork = new Artwork()
                {
                    Title = title,
                    Desciption = description,
                    ImageURL = pic,
                    Category = cat,
                    ArtistId = artistId
                };

                db.Artworks.InsertOnSubmit(artwork);
                db.SubmitChanges();
                return artwork.Id; 
            }
            catch (Exception ex)
            {
                
                ex.GetBaseException();
                return -1;
            }
        }

        // ADD LISTING FOR AN EXISTING ARTWORK (For when the artist is ready to sell)
        public bool AddListing(int artworkId, bool isOriginal, decimal price, int quantity, DateTime? auctionEndDate)
        {
            try
            {
                var listing = new Listing()
                {
                    ArtworkId = artworkId,
                    IsOriginal = isOriginal,
                    Price = price,
                    Quantity = isOriginal ? 1 : quantity, // Force quantity to 1 for originals
                    AuctionEndDate = isOriginal ? auctionEndDate : null,
                    IsSold = false,
                    DateCreated = DateTime.Now,
                    Status = "Draft" // Start as draft for admin approval
                };

                db.Listings.InsertOnSubmit(listing);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                // Log error
                ex.GetBaseException();
                return false;
            }
        }


        // MANAGER FUNCTIONS

        // GET PENDING LISTINGS (On Manager Dashboard)
        public List<Listing> GetPendingListings()
        {
            //the admin uses this 
            var tempList = (from l in db.Listings
                    where l.Status == "Draft"
                    select l);

            List<Listing> listings = new List<Listing>();
            if (tempList != null)
            {
                foreach (var l in tempList)
                {
                    listings.Add(new Listing
                    {
                        Id = l.Id,
                        ArtworkId = l.ArtworkId,
                        IsOriginal = l.IsOriginal,
                        Price = l.Price,
                        CurrentBid = l.CurrentBid,
                        Quantity = l.Quantity,
                        AuctionEndDate = l.AuctionEndDate,
                        Status = l.Status,
                        IsSold = l.IsSold,
                        DateCreated = l.DateCreated
                    });
                }
                return listings;
            }
            else
            {
                return null;
            }
        }

        // APPROVE LISTING (On Manager Dashboard - "Approve" button)
        public bool ApproveListing(int listingId)
        {
            var listing = (from l in db.Listings where l.Id == listingId select l).FirstOrDefault();
            if (listing != null)
            {
                listing.Status = "Active";
                db.SubmitChanges();
                return true;
            }
            return false;
        }

        // REJECT LISTING (On Manager Dasboard - "Reject" button)
        public bool RejectListing(int listingId)
        {
            //manager uses this to approve the listing
            var listing = (from l in db.Listings where l.Id == listingId select l).FirstOrDefault();
            if (listing != null)
            {
                listing.Status = "Rejected";
                db.SubmitChanges();
                return true;
            }
            return false;
        }


        // GET ALL UNVERIFIED ARTISTS (For Admin Dashboard - "Pending Artists" list)
        public List<UnverifiedArtist> GetUnverifiedArtists()
        {
            // Join Artists and Users tables to get full details
            var unverifiedArtists = (from a in db.Artists
                                     join u in db.Users on a.Id equals u.Id
                                     where a.IsVerified == false // Get only unverified artists
                                     select new UnverifiedArtist // Use a custom class to hold the combined data
                                     {
                                         ArtistId = a.Id,
                                         FirstName = u.firstName,
                                         LastName = u.lastName,
                                         Email = u.Email,
                                         Bio = a.Bio,
                                         WebsiteUrl = a.Socials
                                     }).ToList();
            if (unverifiedArtists != null) { 
                return unverifiedArtists;
            }
            else
            {
                return null;
            }
           
        }

        // GET UNVERIFIED ARTIST BY ID (For Admin Dashboard - "About Artist" view)
        public UnverifiedArtist GetUnverifiedArtistById(int artistId)
        {
            var artistInfo = (from a in db.Artists
                              join u in db.Users on a.Id equals u.Id
                              where a.Id == artistId && a.IsVerified == false
                              select new UnverifiedArtist
                              {
                                  ArtistId = a.Id,
                                  FirstName = u.firstName,
                                  LastName = u.lastName,
                                  Email = u.Email,
                                  PhoneNumber = u.PhoneNumber,
                                  Bio = a.Bio,
                                  WebsiteUrl = a.Socials
                              }).FirstOrDefault();
            if (artistInfo!=null)
            {
                return artistInfo;
            }
            else
            {
                return null;
            }
            
        }

        //ARTIST USE THIS TO APPLY AND AWAIT APPROVAL
        public bool ApplyToBecomeArtist(int userId, string bio, string socials)
        {
            try
            {
                // 1. Get the user
                var user = (from u in db.Users where u.Id == userId select u).FirstOrDefault();
                if (user == null) return false;

                // 2. Check if they are already an artist or have already applied
                var existingArtist = (from a in db.Artists where a.Id == userId select a).FirstOrDefault();
                if (existingArtist != null) return false; // Already an artist or has a pending application

                // 3. Create an artist profile with IsVerified = false
                var artist = new Artist()
                {
                    Id = userId, 
                    Bio = bio,
                    Socials = socials,
                    IsVerified = false // Must be approved by an admin
                };

                db.Artists.InsertOnSubmit(artist);

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }


        //MANAGER USES IT TO VERIFY THE ARTIST
        public bool VerifyArtist(int ArtistId, bool isApproved)
        {
            try
            {
                var artist = (from a in db.Artists 
                              where a.Id == ArtistId 
                              select a).FirstOrDefault();

                var user = (from u in db.Users 
                            where u.Id == ArtistId 
                            select u).FirstOrDefault();

                if (artist != null && user != null)
                {
                    if (isApproved)
                    {
                        artist.IsVerified = true;
                        user.Type = "Artist"; // manager will then change their user type to approve them as an artist
                    }
                    else
                    {
                        // If rejected, delete their artist application
                        db.Artists.DeleteOnSubmit(artist);
                        user.Type = "Customer";
                    }
                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ex.GetBaseException();
                return false;
            }
        }

        // INVOICE & ORDER FUNCTIONS

        // CREATE ORDER AND INVOICE (Called during Checkout)
        public int CreateOrderFromCart(int userId, string shippingAddress)
        {
            try
            {
                // 1. Get user's cart and items
                var userCart = (from c in db.Carts where c.UserId == userId select c).FirstOrDefault();
                if (userCart == null) return -1;

                var cartItems = (from ci in db.CartItems
                                 where ci.CartId == userCart.CartId
                                 select ci).ToList();

                if (!cartItems.Any()) return -1;

                // 2. Calculate total amount from cart items and their listings
                decimal totalAmount = 0;
                foreach (var item in cartItems)
                {
                    var listing = (from l in db.Listings
                                   where l.Id == item.ListingId
                                   select l).FirstOrDefault();
                    if (listing != null)
                    {
                        totalAmount += item.Quantity * listing.Price;
                    }
                }

                // 3. Create the Order 
                var order = new Order()
                {
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    Status = "Processing",
                    DeliveryAddress = shippingAddress,
                    InvoiceId = null // will be set after invoice creation
                };
                db.Orders.InsertOnSubmit(order);
                db.SubmitChanges(); 

                // 4. Create OrderItems and update Listing quantities
                foreach (CartItem item in cartItems)
                {
                    var listing = (from l in db.Listings
                                   where l.Id == item.ListingId
                                   select l).FirstOrDefault();

                    if (listing != null)
                    {
                        // Create OrderItem
                        var orderItem = new OrderItem()
                        {
                            OrderId = order.OrderId,
                            ListingId = item.ListingId,
                            Quantity = item.Quantity,
                            UnitPrice = listing.Price,
                            LineTotal = item.Quantity * listing.Price
                        };
                        db.OrderItems.InsertOnSubmit(orderItem);

                        // Update Listing stock (for replicas)
                        if (!listing.IsOriginal)
                        {
                            listing.Quantity -= item.Quantity;
                            if (listing.Quantity < 0) listing.Quantity = 0;
                        }
                        else
                        {
                            listing.IsSold = true;
                        }
                    }
                }

                // 5. Create the Invoice 
                var invoice = new Invoice()
                {
                    
                    InvoiceNumber = "INV-" + DateTime.Now.Year + "-" + order.OrderId.ToString("D5"), // convert order id to 5 digit string
                    UserId = userId,
                    IssueDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(7),
                    TotalAmount = totalAmount,
                    Status = "Issued",
                    PayFastPaymentId = null,
                    Notes = "Payment for order #" + order.OrderId
                };
                db.Invoices.InsertOnSubmit(invoice);
                db.SubmitChanges(); // Submit to get InvoiceId

                // 6. LINK THEM: Update the Order with the InvoiceId
                order.InvoiceId = invoice.Id;
                db.SubmitChanges(); // Final save to link them

                // 7. Clear the user's cart
                db.CartItems.DeleteAllOnSubmit(cartItems);
                db.SubmitChanges();

                return invoice.Id; // Return the new InvoiceId
            }
            catch (Exception ex)
            {
                // Log the exception
                ex.GetBaseException();
                return -1;
            }
        }

        // GET INVOICE BY ID (For Invoice View Page)
        public Invoice GetInvoiceById(int invoiceId)
        {
            var tempInvoice = (from i in db.Invoices
                               where i.Id == invoiceId
                               select i).FirstOrDefault();
            if (tempInvoice != null) { 
                Invoice invoice = new Invoice
                {
                    Id = tempInvoice.Id,
                    InvoiceNumber = tempInvoice.InvoiceNumber,
                    UserId = tempInvoice.UserId,
                    IssueDate = tempInvoice.IssueDate,
                    DueDate = tempInvoice.DueDate,
                    TotalAmount = tempInvoice.TotalAmount,
                    TaxAmount = tempInvoice.TaxAmount,
                    Status = tempInvoice.Status,
                    PayFastPaymentId = tempInvoice.PayFastPaymentId,
                    Notes = tempInvoice.Notes
                };
                return invoice;
            }
            else
            {
                return null;
            }

        }

        // GET INVOICES FOR USER (For User Profile/Order History)
        public List<Invoice> GetInvoicesForUser(int userId)
        {
            var tempInvoice = (from i in db.Invoices
                    where i.UserId == userId
                    orderby i.IssueDate descending
                    select i);
            List<Invoice> invoices = new List<Invoice>();
            if (tempInvoice != null)
            {
                foreach (var i in tempInvoice)
                {
                    invoices.Add(new Invoice
                    {
                        Id = i.Id,
                        InvoiceNumber = i.InvoiceNumber,
                        UserId = i.UserId,
                        IssueDate = i.IssueDate,
                        DueDate = i.DueDate,
                        TotalAmount = i.TotalAmount,
                        TaxAmount = i.TaxAmount,
                        Status = i.Status,
                        PayFastPaymentId = i.PayFastPaymentId,
                        Notes = i.Notes
                    });
                }
                return invoices;
            }
            else
            {
                return null;
            }
        }

        // UPDATE INVOICE STATUS (e.g., when payment is confirmed via PayFast)
        public bool UpdateInvoiceStatus(int invoiceId, string status, string payFastPaymentId)
        {
            var invoice = (from i in db.Invoices
                           where i.Id == invoiceId
                           select i).FirstOrDefault();

            if (invoice != null)
            {
                invoice.Status = status;
                if (!string.IsNullOrEmpty(payFastPaymentId))
                {
                    invoice.PayFastPaymentId = payFastPaymentId;
                }
                db.SubmitChanges();
                return true;
            }
            return false;
        }

        // GET ORDER DETAILS FOR INVOICE (For displaying invoice items)
        public List<OrderItem> GetOrderItemsForInvoice(int invoiceId)
        {
            // First, get the Order linked to this Invoice
            var order = (from o in db.Orders
                         where o.InvoiceId == invoiceId 
                         select o).FirstOrDefault();

            if (order != null)
            {
                // Now get the items for that order
                var tempOrder = (from oi in db.OrderItems
                        where oi.OrderId == order.OrderId
                        select oi);
                List<OrderItem> orders = new List<OrderItem>();
                if (tempOrder != null)
                {
                    foreach (var oi in tempOrder)
                    {
                        orders.Add(new OrderItem
                        {
                            OrderItemId = oi.OrderItemId,
                            OrderId = oi.OrderId,
                            ListingId = oi.ListingId,
                            Quantity = oi.Quantity,
                            UnitPrice = oi.UnitPrice,
                            LineTotal = oi.LineTotal
                        });
                    }
                    return orders;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
           
        }

        // GET ORDER FOR A SPECIFIC INVOICE
        public Order GetOrderForInvoice(int invoiceId)
        {
            var tempOrder = (from o in db.Orders
                    where o.InvoiceId == invoiceId // The foreign key is in Orders
                    select o).FirstOrDefault();
            if (tempOrder != null)
            {
                Order order = new Order
                {
                    OrderId = tempOrder.OrderId,
                    UserId = tempOrder.UserId,
                    OrderDate = tempOrder.OrderDate,
                    TotalAmount = tempOrder.TotalAmount,
                    DeliveryAmount = tempOrder.DeliveryAmount,
                    Status = tempOrder.Status,
                    DeliveryAddress = tempOrder.DeliveryAddress,
                    InvoiceId = tempOrder.InvoiceId
                };
                return order;
            }
            else
            {
                return null;
            }
        }

        // GET INVOICE FOR A SPECIFIC ORDER
        public Invoice GetInvoiceForOrder(int orderId)
        {
            var order = (from o in db.Orders where o.OrderId == orderId select o).FirstOrDefault();
            if (order != null && order.InvoiceId.HasValue)
            {
                var invoice = (from i in db.Invoices 
                               where i.Id == order.InvoiceId 
                               select i).FirstOrDefault();
                if (invoice != null)
                {
                    Invoice invoice1 = new Invoice
                    {
                        Id = invoice.Id,
                        InvoiceNumber = invoice.InvoiceNumber,
                        UserId = invoice.UserId,
                        IssueDate = invoice.IssueDate,
                        DueDate = invoice.DueDate,
                        TotalAmount = invoice.TotalAmount,
                        TaxAmount = invoice.TaxAmount,
                        Status = invoice.Status,
                        PayFastPaymentId = invoice.PayFastPaymentId,
                        Notes = invoice.Notes
                    };
                    return invoice1;
                }
                else
                {
                    return null;
                }
            }
            return null;
        }

        public List<UnverifiedArtist> GetArtists()
        {
            // Join Artists and Users tables to get full details for verified artists
            var verifiedArtists = (from a in db.Artists
                                   join u in db.Users on a.Id equals u.Id
                                   where a.IsVerified == true // Get only verified artists
                                   select new UnverifiedArtist
                                   {
                                       ArtistId = a.Id,
                                       FirstName = u.firstName,
                                       LastName = u.lastName,
                                       Email = u.Email,
                                       PhoneNumber = u.PhoneNumber,
                                       Bio = a.Bio,
                                       WebsiteUrl = a.Socials
                                   }).ToList();

            return verifiedArtists != null ? verifiedArtists : null;
        }

        public bool DeleteArt(int artID)
        {
            try
            {
                // First delete associated listings
                var listingsToDelete = (from l in db.Listings
                                        where l.ArtworkId == artID
                                        select l).ToList();

                db.Listings.DeleteAllOnSubmit(listingsToDelete);

                // Then delete the artwork
                var artToDel = (from a in db.Artworks
                                where a.Id == artID
                                select a).FirstOrDefault();

                if (artToDel != null)
                {
                    db.Artworks.DeleteOnSubmit(artToDel);
                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DeleteArt error: " + ex.Message);
                return false;
            }
        }

        public bool UpdateArt(int artId, string title, string description, string category,
                             int quantity, decimal price,DateTime auctionEndDate)
        {
            try
            {
                Artwork art = (from a in db.Artworks
                               where a.Id == artId
                               select a).FirstOrDefault();

                if (art == null) return false;

                // Update artwork properties (check for empty strings)
                art.Title = !string.IsNullOrEmpty(title) ? title : art.Title;
                art.Desciption = !string.IsNullOrEmpty(description) ? description : art.Desciption;
                art.Category = !string.IsNullOrEmpty(category) ? category : art.Category;

                // Find the FIRST listing for this artwork 
                var listing = (from l in db.Listings
                               where l.ArtworkId == artId
                               select l).FirstOrDefault();

                if (listing != null)
                {
                    // Only update quantity for replicas (originals always have quantity 1)
                    
                    if (!listing.IsOriginal)
                    {
                        UpdateListing(listing.Id, price, quantity, null);
                    }
                    else
                    {
                        UpdateListing(listing.Id, price, 1, auctionEndDate);
                    }
                }

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("UpdateArt error: " + ex.Message);
                return false;
            }
        }

        public bool UpdateArtist(int artistId, string bio, string socials)
        {
            try
            {
                var artist = (from a in db.Artists
                              where a.Id == artistId
                              select a).FirstOrDefault();

                if (artist == null) return false;

                artist.Bio = bio;
                artist.Socials = socials;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("UpdateArtist error: " + ex.Message);
                return false;
            }
        }

        public bool EditProfile(int userId, string firstName, string lastName,
                               string password, string phone)
        {
            try
            {
                var usr = (from u in db.Users
                           where u.Id == userId
                           select u).FirstOrDefault();

                if (usr == null) return false;

                // Update name fields if provided
                if (!string.IsNullOrEmpty(firstName)) usr.firstName = firstName;
                if (!string.IsNullOrEmpty(lastName)) usr.lastName = lastName;

                // Only update password if provided (and hash it!)
                if (!string.IsNullOrEmpty(password))
                {
                    usr.Password = Secrecy.HashPassword(password);
                }

                usr.PhoneNumber = phone;

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("EditProfile error: " + ex.Message);
                return false;
            }
        }

        public List<Artwork> GetArtworksByArtist(int artistId)
        {
            try
            {
                // Step 1: Get active listing artwork IDs
                var activeArtworkIds = (from l in db.Listings
                                        where l.Status == "Active"
                                        && ((!l.IsOriginal && l.Quantity > 0) ||
                                            (l.IsOriginal && l.AuctionEndDate > DateTime.Now))
                                        select l.ArtworkId).Distinct().ToList();

                // Step 2: Filter artworks by artistId AND only those with active listings
                var tempArtworks = (from a in db.Artworks
                                    where a.ArtistId == artistId
                                    && activeArtworkIds.Contains(a.Id)
                                    select a).ToList();

                // Step 3: Map into a clean list
                List<Artwork> artworks = new List<Artwork>();
                foreach (var a in tempArtworks)
                {
                    artworks.Add(new Artwork
                    {
                        Id = a.Id,
                        ArtistId = a.ArtistId,
                        Title = a.Title,
                        Desciption = a.Desciption,
                        ImageURL = a.ImageURL,
                        Category = a.Category
                    });
                }
                return artworks;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetArtworksByArtist error: " + ex.Message);
                return new List<Artwork>();
            }
        }

        // GET ALL LISTINGS BY ARTIST
        public List<Listing> GetListingsByArtist(int artistId)
        {
            try
            {
                // Join listings with artworks to filter by artist
                var tempListings = (from l in db.Listings
                                    join a in db.Artworks on l.ArtworkId equals a.Id
                                    where a.ArtistId == artistId
                                    && l.Status == "Active"
                                    select l).ToList();

                List<Listing> listings = new List<Listing>();
                foreach (var l in tempListings)
                {
                    listings.Add(new Listing
                    {
                        Id = l.Id,
                        ArtworkId = l.ArtworkId,
                        IsOriginal = l.IsOriginal,
                        Price = l.Price,
                        CurrentBid = l.CurrentBid,
                        Quantity = l.Quantity,
                        AuctionEndDate = l.AuctionEndDate,
                        Status = l.Status,
                        IsSold = l.IsSold,
                        DateCreated = l.DateCreated
                    });
                }
                return listings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetListingsByArtist error: " + ex.Message);
                return null;
            }
        }

        // REMOVE ITEM FROM CART
        public bool RemoveCartItem(int cartId, int listingId)
        {
            try
            {
                var item = (from ci in db.CartItems
                            where ci.CartId == cartId && ci.ListingId == listingId
                            select ci).FirstOrDefault();
                if (item != null)
                {
                    db.CartItems.DeleteOnSubmit(item);
                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("RemoveCartItem error: " + ex.Message);
                return false;
            }
        }

        // CLEAR ALL ITEMS IN CART
        public bool ClearCart(int cartId)
        {
            try
            {
                var items = (from ci in db.CartItems
                             where ci.CartId == cartId
                             select ci).ToList();
                if (items.Any())
                {
                    db.CartItems.DeleteAllOnSubmit(items);
                    db.SubmitChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ClearCart error: " + ex.Message);
                return false;
            }
        }

        // DELETE LISTING (e.g., admin removes a listing)
        public bool DeleteListing(int listingId)
        {
            try
            {
                var listing = (from l in db.Listings where l.Id == listingId select l).FirstOrDefault();
                if (listing != null)
                {
                    db.Listings.DeleteOnSubmit(listing);
                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DeleteListing error: " + ex.Message);
                return false;
            }
        }

        // UPDATE LISTING (admin/artist can change price, quantity, etc.)
        public bool UpdateListing(int listingId, decimal price, int quantity, DateTime? auctionEndDate)
        {
            try
            {
                var listing = (from l in db.Listings where l.Id == listingId select l).FirstOrDefault();
                if (listing == null) return false;

                listing.Price = price;
                if (!listing.IsOriginal)
                {
                    listing.Quantity = quantity;
                }
                else
                {
                    listing.AuctionEndDate = (DateTime)auctionEndDate;
                }

                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("UpdateListing error: " + ex.Message);
                return false;
            }
        }

    }

    // Data Contract to hold combined user and artist data 
    [DataContract]
    public class UnverifiedArtist
    {
        [DataMember]
        public int ArtistId { get; set; }

        [DataMember]
        public string FirstName { get; set; }

        [DataMember]
        public string LastName { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public string Bio { get; set; }

        [DataMember]
        public string WebsiteUrl { get; set; }
    }
}