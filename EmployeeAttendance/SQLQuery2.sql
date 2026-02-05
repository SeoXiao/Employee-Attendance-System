SELECT * FROM users
 
 CREATE TABLE schedule
 (
	id INT PRIMARY KEY IDENTITY (1,1),
	employeeID VARCHAR (MAX) NULL,
	start DATE NULL,
	ends DATE NULL,
	time_in TIME NULL,
	time_out TIME NULL,
	Breaks TIME NULL,
	salary int NULL,
 )

 SELECT * FROM schedule
 

ALTER TABLE schedule
 ADD STATUS VARCHAR (MAX) NULL