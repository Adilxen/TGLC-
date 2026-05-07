SELECT * FROM Users

INSERT INTO WebForms(Form_Id, Form_Name, Active,Insert_User ,Insert_Date)
VALUES('CallMasterSetupLink','Call Master Setup',1,1,GETDATE()),('CallLogUploadLink','Call Log Upload',1,1,GETDATE()),('CallLogsDashboardLink','Call Logs Dashboard',1,1,GETDATE())
SELECT * FROM WebForms

SELECT * FROM Roles

SELECT * FROM CallMasterNumber

SELECT * FROM CallUploadBatch 
SELECT * FROM CallLogFact 
SELECT * FROM CallLogReject 
SELECT * FROM CallDailySummary 

SELECT * FROM CallHeaderAlias

SELECT * FROM CallStatusMapping
