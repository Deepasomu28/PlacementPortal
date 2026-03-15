
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP PROCEDURE IF EXISTS dbo.PRO_ClearAllTables;
GO

CREATE OR ALTER PROCEDURE dbo.PRO_ClearAllTables
AS
BEGIN
    SET NOCOUNT ON;


    IF OBJECT_ID('CartItems', 'U') IS NOT NULL DELETE FROM CartItems;

    IF OBJECT_ID('WishList', 'U') IS NOT NULL DELETE FROM WishList;

    IF OBJECT_ID('ProductReviews', 'U') IS NOT NULL DELETE FROM ProductReviews;

    IF OBJECT_ID('UserOTP', 'U') IS NOT NULL DELETE FROM UserOTP;

    IF OBJECT_ID('Notification', 'U') IS NOT NULL DELETE FROM Notification;

    IF OBJECT_ID('ExceptionLog', 'U') IS NOT NULL DELETE FROM ExceptionLog;

    IF OBJECT_ID('JoinAgency', 'U') IS NOT NULL DELETE FROM JoinAgency;

    IF OBJECT_ID('MyOrderProducts', 'U') IS NOT NULL DELETE FROM MyOrderProducts;

    IF OBJECT_ID('MyOrders', 'U') IS NOT NULL DELETE FROM MyOrders;

    IF OBJECT_ID('Orders', 'U') IS NOT NULL DELETE FROM Orders;

    IF OBJECT_ID('Cart', 'U') IS NOT NULL DELETE FROM Cart;

    IF OBJECT_ID('Address', 'U') IS NOT NULL DELETE FROM Address;

    IF OBJECT_ID('Stock', 'U') IS NOT NULL DELETE FROM Stock;

    IF OBJECT_ID('DiscountForPharmacy', 'U') IS NOT NULL DELETE FROM DiscountForPharmacy;

    IF OBJECT_ID('DiscountForProducts', 'U') IS NOT NULL DELETE FROM DiscountForProducts;

    IF OBJECT_ID('Products', 'U') IS NOT NULL DELETE FROM Products;

    IF OBJECT_ID('Discount', 'U') IS NOT NULL DELETE FROM Discount;

    IF OBJECT_ID('Supplier', 'U') IS NOT NULL DELETE FROM Supplier;

    IF OBJECT_ID('Pharmacy', 'U') IS NOT NULL DELETE FROM Pharmacy;
    
    IF OBJECT_ID('UserProfile', 'U') IS NOT NULL DELETE FROM UserProfile;

    IF OBJECT_ID('Roles', 'U') IS NOT NULL DELETE FROM Roles;

    IF OBJECT_ID('Modules', 'U') IS NOT NULL DELETE FROM Modules;
    
    IF OBJECT_ID('Settings', 'U') IS NOT NULL DELETE FROM Settings;

END
GO