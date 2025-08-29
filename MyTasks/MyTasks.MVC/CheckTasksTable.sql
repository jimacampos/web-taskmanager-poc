-- Check if you need to update your existing Tasks table
-- Run this to ensure your table is properly configured for the application

-- First, let's see what your current table looks like
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Tasks'
ORDER BY ORDINAL_POSITION;

-- If your table exists but doesn't have the right structure, run this:
-- (Uncomment the lines below if needed)

/*
-- Drop existing table if you want to recreate it (WARNING: This will delete all data!)
IF OBJECT_ID('dbo.Tasks', 'U') IS NOT NULL
    DROP TABLE [dbo].[Tasks];

-- Create the table with the correct structure
CREATE TABLE [dbo].[Tasks](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [Name] [varchar](50) NOT NULL,
    [Description] [varchar](100) NULL,
    [DueDate] [datetime] NULL,
    [State] [varchar](20) NOT NULL,
    [CreatedDate] [datetime] NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Tasks] PRIMARY KEY CLUSTERED ([Id] ASC)
) ON [PRIMARY];

-- Add some test data
INSERT INTO [dbo].[Tasks] ([Name], [Description], [DueDate], [State], [CreatedDate])
VALUES 
    ('Test Task', 'This is a test task from the database setup', DATEADD(day, 5, GETDATE()), 'New', GETDATE()),
    ('Another Test', 'Testing enum conversion', NULL, 'InProgress', GETDATE());
*/