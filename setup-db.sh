#!/bin/bash

#section 1, the cleanup 
DB_NAME="TravelAgencyEF"
SERVER="localhost,1433"
USER="sa"
PASSWORD="VeryStrong!Passw0rd"

echo "Dropping all tables in database"

sqlcmd -S $SERVER -U $USER -P "$PASSWORD" -C -d $DB_NAME -Q "
-- Drop all foreign key constraints first
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql += 'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + '.' + QUOTENAME(OBJECT_NAME(parent_object_id)) + 
               ' DROP CONSTRAINT ' + QUOTENAME(name) + ';'
FROM sys.foreign_keys;

EXEC sp_executesql @sql;

-- Now drop all tables
DECLARE @sql2 NVARCHAR(MAX) = N'';
SELECT @sql2 += 'DROP TABLE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + '.' + QUOTENAME(name) + ';'
FROM sys.tables;
EXEC sp_executesql @sql2;

-- Drop all views (if any)
DECLARE @sql3 NVARCHAR(MAX) = N'';
SELECT @sql3 += 'DROP VIEW ' + QUOTENAME(SCHEMA_NAME(schema_id)) + '.' + QUOTENAME(name) + ';'
FROM sys.views;
EXEC sp_executesql @sql3;

-- Drop all stored procedures (if any)
DECLARE @sql4 NVARCHAR(MAX) = N'';
SELECT @sql4 += 'DROP PROCEDURE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + '.' + QUOTENAME(name) + ';'
FROM sys.procedures;
EXEC sp_executesql @sql4;
"



echo "All tables dropped "


#section 2

sqlcmd -S $SERVER -U $USER -P "$PASSWORD" -C -Q "
USE master;
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '${DB_NAME}')
BEGIN
    CREATE DATABASE ${DB_NAME};
END
"

if [ $? -ne 0 ]; then
    echo "Failed to create database!"
    exit 1
fi

echo "Database ${DB_NAME} ready!"

echo "Creating database and adding sample data..."

sqlcmd -S $SERVER -U $USER -P "$PASSWORD" -C -Q "
USE master;
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '${DB_NAME}')
BEGIN
    CREATE DATABASE ${DB_NAME};
END
"

if [ $? -ne 0 ]; then
    echo "Failed to create database!"
    exit 1
fi

echo "Database ${DB_NAME} ready!"

sqlcmd -S $SERVER -U $USER -P "$PASSWORD" -C -d $DB_NAME -Q "
-- Create tables
CREATE TABLE Country (
    IdCountry INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(120) NOT NULL
);

CREATE TABLE Trip (
    IdTrip INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(120) NOT NULL,
    Description NVARCHAR(220) NOT NULL,
    DateFrom DATETIME NOT NULL,
    DateTo DATETIME NOT NULL,
    MaxPeople INT NOT NULL
);

CREATE TABLE Client (
    IdClient INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(120) NOT NULL,
    LastName NVARCHAR(120) NOT NULL,
    Email NVARCHAR(120) NOT NULL,
    Telephone NVARCHAR(120) NOT NULL,
    Pesel NVARCHAR(120) NOT NULL
);

CREATE TABLE Country_Trip (
    IdCountry INT NOT NULL,
    IdTrip INT NOT NULL,
    PRIMARY KEY (IdCountry, IdTrip),
    FOREIGN KEY (IdCountry) REFERENCES Country(IdCountry),
    FOREIGN KEY (IdTrip) REFERENCES Trip(IdTrip)
);

CREATE TABLE Client_Trip (
    IdClient INT NOT NULL,
    IdTrip INT NOT NULL,
    RegisteredAt DATETIME NOT NULL,
    PaymentDate DATETIME NULL,
    PRIMARY KEY (IdClient, IdTrip),
    FOREIGN KEY (IdClient) REFERENCES Client(IdClient),
    FOREIGN KEY (IdTrip) REFERENCES Trip(IdTrip)
);

-- Insert sample countries
INSERT INTO Country (Name) VALUES
('Poland'),
('Germany'),
('France'),
('Italy'),
('Spain');

-- Insert sample trips
INSERT INTO Trip (Name, Description, DateFrom, DateTo, MaxPeople) VALUES
('Warsaw Adventure', 'Explore the capital of Poland', '2026-03-01', '2026-03-05', 20),
('Berlin History', 'Discover Berlin', '2026-04-10', '2026-04-15', 15),
('Paris Romance', 'City of love', '2026-05-01', '2026-05-07', 25);

-- Link trips to countries
INSERT INTO Country_Trip (IdCountry, IdTrip) VALUES
(1, 1),
(2, 2),
(3, 3);

-- Insert sample clients
INSERT INTO Client (FirstName, LastName, Email, Telephone, Pesel) VALUES
('John', 'Smith', 'john@example.com', '123456789', '12345678901'),
('Jane', 'Doe', 'jane@example.com', '987654321', '98765432109');

-- Assign clients to trips
INSERT INTO Client_Trip (IdClient, IdTrip, RegisteredAt, PaymentDate) VALUES
(1, 1, '2026-01-15', '2026-01-20'),
(2, 3, '2026-01-20', NULL);
"

if [ $? -eq 0 ]; then
    echo ""
    echo "Database setup complete!"
    echo "Now run: dotnet run"
else
    echo ""
    echo "Something went wrong creating tables!"
    exit 1
fi