-- Run this script to update your existing Tasks table to work properly with Entity Framework
-- This adds the missing primary key constraint and identity specification

-- First, check if the table has data and if Id column needs to be modified
-- If you have existing data, you might need to adjust this script

-- Drop the table if it exists and recreate it properly
IF OBJECT_ID('dbo.Tasks', 'U') IS NOT NULL
BEGIN
    -- If you have important data, export it first!
    -- BACKUP your data before running this!
    DROP TABLE [dbo].[Tasks];
END

-- Create the table with proper constraints
CREATE TABLE [dbo].[Tasks](
    [Id] [int] IDENTITY(1,1) NOT NULL,  -- Added IDENTITY for auto-increment
    [Name] [varchar](50) NOT NULL,
    [Description] [varchar](100) NULL,
    [DueDate] [datetime] NULL,
    [State] [varchar](20) NOT NULL,
    [CreatedDate] [datetime] NULL,
    CONSTRAINT [PK_Tasks] PRIMARY KEY CLUSTERED ([Id] ASC)  -- Added primary key constraint
) ON [PRIMARY]

-- Add some sample data to test
INSERT INTO [dbo].[Tasks] ([Name], [Description], [DueDate], [State], [CreatedDate])
VALUES 
    ('Welcome Task', 'This is your first task in the database!', DATEADD(day, 7, GETDATE()), 'New', GETDATE()),
    ('Database Migration', 'Successfully migrated from in-memory to SQL Server', NULL, 'Completed', GETDATE());