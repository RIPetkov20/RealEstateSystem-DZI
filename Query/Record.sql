USE RealEstateSystemDB
INSERT INTO Areas (Name) VALUES (N'Благоевград');
INSERT INTO Areas (Name) VALUES (N'Бургас');
INSERT INTO Areas (Name) VALUES (N'Варна');
INSERT INTO Areas (Name) VALUES (N'Велико Търново');
INSERT INTO Areas (Name) VALUES (N'Видин');
INSERT INTO Areas (Name) VALUES (N'Враца');
INSERT INTO Areas (Name) VALUES (N'Габрово');
INSERT INTO Areas (Name) VALUES (N'Добрич');
INSERT INTO Areas (Name) VALUES (N'Кърджали');
INSERT INTO Areas (Name) VALUES (N'Кюстендил');
INSERT INTO Areas (Name) VALUES (N'Ловеч');
INSERT INTO Areas (Name) VALUES (N'Монтана');
INSERT INTO Areas (Name) VALUES (N'Пазарджик');
INSERT INTO Areas (Name) VALUES (N'Перник');
INSERT INTO Areas (Name) VALUES (N'Плевен');
INSERT INTO Areas (Name) VALUES (N'Пловдив');
INSERT INTO Areas (Name) VALUES (N'Разград');
INSERT INTO Areas (Name) VALUES (N'Русе');
INSERT INTO Areas (Name) VALUES (N'Силистра');
INSERT INTO Areas (Name) VALUES (N'Сливен');
INSERT INTO Areas (Name) VALUES (N'Смолян');
INSERT INTO Areas (Name) VALUES (N'София');
INSERT INTO Areas (Name) VALUES (N'Стара Загора');
INSERT INTO Areas (Name) VALUES (N'Търговище');
INSERT INTO Areas (Name) VALUES (N'Хасково');
INSERT INTO Areas (Name) VALUES (N'Шумен');
INSERT INTO Areas (Name) VALUES (N'Ямбол');

INSERT INTO PropertyTypes (Name)
VALUES
(N'Къща'),
(N'Апартамент'),
(N'Офис');

INSERT INTO ConstructionTypes (Name) VALUES (N'Тухла');
INSERT INTO ConstructionTypes (Name) VALUES (N'Панел');
INSERT INTO ConstructionTypes (Name) VALUES (N'ЕПК/ПК');
INSERT INTO ConstructionTypes (Name) VALUES (N'Гредоред');


INSERT INTO DegreesOfCompletion (Name) VALUES (N'Завършен');
INSERT INTO DegreesOfCompletion (Name) VALUES (N'В строеж');
INSERT INTO DegreesOfCompletion (Name) VALUES (N'В проект');

INSERT INTO Floors (Name) VALUES (N'Едноетажна къща');
INSERT INTO Floors (Name) VALUES (N'Двуетажна къща');
INSERT INTO Floors (Name) VALUES (N'Триетажна къща');
INSERT INTO Floors (Name) VALUES (N'Четириетажна и по-голяма');
INSERT INTO Floors (Name) VALUES (N'Етаж от къща');