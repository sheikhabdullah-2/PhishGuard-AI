CREATE DATABASE PhishGuardDB;
 

USE PhishGuardDB;
 

CREATE TABLE ScanHistory
(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    URL NVARCHAR(2048),
    RiskScore INT,
    Result NVARCHAR(50),
    Explanation NVARCHAR(1000),
    ScanDate DATETIME DEFAULT GETDATE()
);
 select * from ScanHistory
 alter table ScanHIstory alter column Explanation Nvarchar(max);
 SELECT 
    URL,
    LEN(Explanation) AS ExplanationLength,
    Explanation
FROM ScanHistory;