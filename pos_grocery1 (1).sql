-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Feb 14, 2026 at 01:23 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `pos_grocery1`
--

-- --------------------------------------------------------

--
-- Table structure for table `products`
--

CREATE TABLE `products` (
  `ProductID` int(11) NOT NULL,
  `ItemName` varchar(150) NOT NULL,
  `Category` varchar(100) NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `Stock` int(11) DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `products`
--

INSERT INTO `products` (`ProductID`, `ItemName`, `Category`, `Price`, `Stock`) VALUES
(1, 'Rice 5kg', 'Snacks', 250.00, 80),
(2, 'Cooking Oil 1L', 'Groceries', 150.00, 96),
(3, 'Instant Noodles', 'Grocery', 20.00, 0),
(4, 'BREADPAN', 'Snacks', 12.00, 0),
(5, 'PATATA', 'Snacks', 12.00, 0),
(6, 'POTATO FRIES', 'Snacks', 12.00, 0),
(7, 'BOY BAWANG', 'Snacks', 23.00, 0),
(8, 'Jablo flakes', 'Snacks', 12.00, 97),
(13, 'chili flakes', 'Snacks', 12.00, 6),
(14, 'mushroom', 'Others', 100.00, 98),
(15, 'coke', 'Drinks', 25.00, 100),
(16, 'pepsi', 'Drinks', 25.00, 95);

-- --------------------------------------------------------

--
-- Table structure for table `roles`
--

CREATE TABLE `roles` (
  `RoleID` int(11) NOT NULL,
  `RoleName` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `roles`
--

INSERT INTO `roles` (`RoleID`, `RoleName`) VALUES
(1, 'Admin'),
(2, 'Cashier');

-- --------------------------------------------------------

--
-- Table structure for table `saleitems`
--

CREATE TABLE `saleitems` (
  `SaleItemID` int(11) NOT NULL,
  `SaleID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `Quantity` int(11) NOT NULL,
  `Subtotal` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `saleitems`
--

INSERT INTO `saleitems` (`SaleItemID`, `SaleID`, `ProductID`, `Quantity`, `Subtotal`) VALUES
(1, 1, 1, 1, 250.00),
(2, 2, 5, 1, 12.00),
(3, 2, 7, 1, 23.00),
(4, 3, 1, 1, 250.00),
(5, 3, 2, 1, 150.00),
(6, 3, 4, 1, 12.00),
(7, 3, 3, 1, 20.00),
(8, 3, 6, 1, 12.00),
(9, 4, 4, 1, 12.00),
(10, 4, 5, 1, 12.00),
(11, 4, 6, 1, 12.00),
(12, 4, 7, 1, 23.00),
(13, 5, 3, 1, 20.00),
(14, 5, 6, 2, 24.00),
(15, 5, 5, 6, 72.00),
(16, 5, 2, 1, 150.00),
(17, 5, 1, 3, 750.00),
(18, 5, 4, 3, 36.00),
(19, 5, 7, 4, 92.00),
(20, 6, 1, 10, 2500.00),
(21, 7, 1, 1, 250.00),
(22, 7, 2, 1, 150.00),
(23, 8, 1, 3, 750.00),
(24, 8, 2, 2, 300.00),
(25, 9, 13, 2, 24.00),
(26, 10, 13, 1, 12.00),
(27, 11, 13, 1, 12.00),
(28, 12, 1, 4, 1000.00),
(29, 13, 1, 2, 500.00),
(30, 13, 2, 1, 150.00),
(31, 14, 14, 2, 200.00),
(32, 14, 16, 5, 125.00),
(33, 14, 8, 3, 36.00);

-- --------------------------------------------------------

--
-- Table structure for table `sales`
--

CREATE TABLE `sales` (
  `SaleID` int(11) NOT NULL,
  `SaleDate` datetime NOT NULL DEFAULT current_timestamp(),
  `TotalAmount` decimal(10,2) NOT NULL,
  `PaymentMethod` varchar(50) NOT NULL,
  `UserID` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sales`
--

INSERT INTO `sales` (`SaleID`, `SaleDate`, `TotalAmount`, `PaymentMethod`, `UserID`) VALUES
(1, '2026-02-08 22:34:40', 250.00, 'Cash', 2),
(2, '2026-02-08 22:43:56', 35.00, 'Cash', 2),
(3, '2026-02-13 10:10:23', 444.00, 'Cash', 1),
(4, '2026-02-13 10:11:21', 59.00, 'Cash', 1),
(5, '2026-02-13 10:24:43', 1144.00, 'Cash', 1),
(6, '2026-02-13 11:12:05', 2500.00, 'Cash', 1),
(7, '2026-02-13 11:13:55', 400.00, 'Cash', 1),
(8, '2026-02-13 12:17:27', 1050.00, 'Cash', 1),
(9, '2026-02-13 12:25:38', 24.00, 'Cash', 1),
(10, '2026-02-13 12:26:22', 12.00, 'Cash', 1),
(11, '2026-02-13 12:29:19', 12.00, 'Cash', 2),
(12, '2026-02-13 14:01:53', 1000.00, 'Cash', 2),
(13, '2026-02-13 14:03:20', 650.00, 'Cash', 2),
(14, '2026-02-13 17:02:24', 361.00, 'Cash', 2);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `UserID` int(11) NOT NULL,
  `Username` varchar(100) NOT NULL,
  `Password` varchar(255) NOT NULL,
  `RoleID` int(11) NOT NULL,
  `IsLoggedIn` tinyint(1) DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`UserID`, `Username`, `Password`, `RoleID`, `IsLoggedIn`) VALUES
(1, 'admin', 'admin123', 1, 0),
(2, 'cashier', 'cashier', 2, 1),
(9, 'lotlot', 'lot123', 2, 0),
(11, 'cashier1', 'cashier123', 2, 0);

--
-- Indexes for dumped tables
--

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`ProductID`);

--
-- Indexes for table `roles`
--
ALTER TABLE `roles`
  ADD PRIMARY KEY (`RoleID`),
  ADD UNIQUE KEY `RoleName` (`RoleName`);

--
-- Indexes for table `saleitems`
--
ALTER TABLE `saleitems`
  ADD PRIMARY KEY (`SaleItemID`),
  ADD KEY `SaleID` (`SaleID`),
  ADD KEY `ProductID` (`ProductID`);

--
-- Indexes for table `sales`
--
ALTER TABLE `sales`
  ADD PRIMARY KEY (`SaleID`),
  ADD KEY `UserID` (`UserID`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`UserID`),
  ADD UNIQUE KEY `Username` (`Username`),
  ADD KEY `RoleID` (`RoleID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `ProductID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `roles`
--
ALTER TABLE `roles`
  MODIFY `RoleID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `saleitems`
--
ALTER TABLE `saleitems`
  MODIFY `SaleItemID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=34;

--
-- AUTO_INCREMENT for table `sales`
--
ALTER TABLE `sales`
  MODIFY `SaleID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `UserID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `saleitems`
--
ALTER TABLE `saleitems`
  ADD CONSTRAINT `saleitems_ibfk_1` FOREIGN KEY (`SaleID`) REFERENCES `sales` (`SaleID`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `saleitems_ibfk_2` FOREIGN KEY (`ProductID`) REFERENCES `products` (`ProductID`) ON UPDATE CASCADE;

--
-- Constraints for table `sales`
--
ALTER TABLE `sales`
  ADD CONSTRAINT `sales_ibfk_1` FOREIGN KEY (`UserID`) REFERENCES `users` (`UserID`) ON UPDATE CASCADE;

--
-- Constraints for table `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `users_ibfk_1` FOREIGN KEY (`RoleID`) REFERENCES `roles` (`RoleID`) ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
