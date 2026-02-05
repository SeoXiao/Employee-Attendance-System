CREATE TABLE user2
(
  id INT PRIMARY KEY IDENTITY(1,1),
  username VARCHAR(MAX) NULL,
  password VARCHAR(MAX) NULL,
  date_register Date NULL
)

 SELECT * FROM user2