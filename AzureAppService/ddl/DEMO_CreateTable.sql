CREATE TABLE environment (
  data_id     INT            NOT NULL,
  data_time   DATETIMEOFFSET NOT NULL,
  temperature DECIMAL(3,1)   NOT NULL,
  humidity    DECIMAL(3,1)   NOT NULL,
  discomfort  DECIMAL(3,1)   NOT NULL,
  CONSTRAINT  PK_environment PRIMARY KEY CLUSTERED (data_id, data_time)
)
GO

CREATE TABLE fan (
  data_id     INT            NOT NULL,
  data_time   DATETIMEOFFSET NOT NULL,
  running     BIT            NOT NULL,
  CONSTRAINT  PK_fan PRIMARY KEY CLUSTERED (data_id, data_time)
)
GO
