-- Add missing music DVDs (IDs 9,10,11,12)
INSERT INTO DVDs (Title, Director, Cast, CategoryId, ReleaseYear, Description, Price, StockQuantity, ImageUrl, IsActive, CreatedAt)
VALUES 
('Midnights', 'Taylor Swift', 'Taylor Swift', 2, 2022, 'Taylor Swift''s tenth studio album featuring pop and electronic music.', 12.99, 50, '/images/music/midnights.jpg', 1, GETUTCDATE()),
('30', 'Adele', 'Adele', 2, 2021, 'Adele''s fourth studio album featuring soul and pop music.', 14.99, 45, '/images/music/30.jpg', 1, GETUTCDATE()),
('Renaissance', 'Beyoncé', 'Beyoncé', 2, 2022, 'Beyoncé''s seventh studio album featuring dance and electronic music.', 15.99, 40, '/images/music/renaissance.jpg', 1, GETUTCDATE()),
('Her Loss', 'Drake & 21 Savage', 'Drake, 21 Savage', 2, 2022, 'Collaborative album by Drake and 21 Savage featuring hip-hop and rap music.', 13.99, 35, '/images/music/herloss.jpg', 1, GETUTCDATE());
