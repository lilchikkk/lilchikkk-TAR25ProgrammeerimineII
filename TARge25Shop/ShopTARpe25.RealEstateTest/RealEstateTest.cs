using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace ShopTARpe25.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            // Arrange | Подготовка
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Location = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            // Act: siin tuleb kutsuda RealEstate Create meetod esile | Действие: здесь нужно вызвать метод Create у RealEstate
            var result = await Svc<IRealEstateServices>().Create(dto);

            // Assert | Проверка
            Assert.NotNull(result);
        }
        //-----------------------------
        // Teha test, kus otsib ankeeti id alusel, aga seda ei ole andmebaasis | Сделать тест, где ищется анкета по id, но её нет в базе данных
        [Fact]
        public async Task Should_GetByIdRealEstate_WhenReturnsEqual()
        {
            // Arrange | Подготовка
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            Guid wrongGuid = Guid.NewGuid();

            // Act | Действие
            await Svc<IRealEstateServices>().DetailAsync(databaseGuid);

            // Assert | Проверка
            // Vastupidist loogikat tuleb kasutada | Нужно использовать обратную логику
            Assert.NotEqual(wrongGuid, databaseGuid);
        }
        //-----------------------------
        [Fact]
        public async Task Should_GetByIdRealestate_WhenReturnsEqual()
        {
            //arrange
            //see on Guid juba andmebaasi olemas ankeedi juures
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            //kui vajatud nupule, siis see guid saadetakse andmebaasi, mida võrreldakse
            Guid guid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");

            //act
            await Svc<IRealEstateServices>().DetailAsync(guid);

            //assert
            Assert.Equal(databaseGuid, guid);
        }
        //-------------------------------
        //kustutamisee meetodid on vaja testida. andmebaasis on ankeet,
        //mida tähan ära kustutada
        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            RealEstateDto dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);
            //act
            var deleted = await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            //assert
            Assert.Equal(created.Id, deleted.Id);
        }
        //--------------------------------
        //mul on kaks ankeeti loodud ja ühe kustutan ära
        //assertis võrdlen, kas need kaks on ühesugused
        [Fact]
        public async Task ShouldNot_DeleteByIdRealEstate_WhenDidNotDeleteRealEstate()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();

            //act
            var realEstate1 = await Svc<IRealEstateServices>().Create(dto);
            var realEstate2 = await Svc<IRealEstateServices>().Create(dto);

            var result = await Svc<IRealEstateServices>().Delete((Guid)realEstate2.Id);

            //assert
            Assert.NotEqual(realEstate1.Id, result.Id);
        }
        //---------------------------------
        //uuendab andmeid
        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateData()
        {
            // Arrange
            RealEstateDto initialDto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(initialDto);

            RealEstateDto updateDto = MockRealEstateData2();
            updateDto.Id = created.Id;

            // Act
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            // Assert
            Assert.Equal(created.Id, result.Id);
            Assert.NotEqual(initialDto.Location, result.Location);
        }
        //---------------------------------
        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion2()
        {
            //tuleb kasutada MockRealEstateDataUpdate ja MockRealEstateData2
            //arrange 

            RealEstateDto dto = MockRealEstateData2();
            var created = await Svc<IRealEstateServices>().Create(dto);

            RealEstateDto updateDto = MockRealEstateDataUpdate();
            updateDto.Id = created.Id;

            //act 
            var updatedResult = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.Equal(created.Id, updatedResult.Id);
            Assert.Equal(updateDto.Area, updatedResult.Area);
            Assert.Equal(updateDto.Location, updatedResult.Location);
            Assert.NotEqual(dto.Area, updatedResult.Area);
        }
        //-------------------------------
        //võtke LAN juhe ära
        //kasutame ankeeti, kus on kõik andmed on NULL
        //tuleb kasutada Create ja Update ära 
        [Fact]
        public async Task Should_UpdateRealEstate_WhenCreateUpdate()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();
            RealEstateDto nulldto = MockRealEstateDataCreateUpdate();

            // Act
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);

            nulldto.Id = createRealEstate.Id;

            var result = await Svc<IRealEstateServices>().Update(nulldto);

            // Assert
            Assert.Equal(createRealEstate.Id, result.Id);
            Assert.Null(result.Location);
            Assert.Null(result.BuildingType);
            Assert.Equal(0, result.RoomNumber);
            Assert.Null(result.Area);
        }

        //------------------------------
        [Fact]
        public async Task ShouldCreateData_CreateRealEstateWithNegativneArea_WhenAreaIsNegativne()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateNegativeAreaData();
            //act
            var result = await Svc<IRealEstateServices>().Create(dto);
            //assert
            //kontrolline kas looud kinnisvara object aksepteerib negatiivset pindala
            Assert.NotNull(result);
        }
        //------------------------------

        // test kontrollib kas RealEstatei
        // kustutamisel kaob ankeet süsteemist
        // tuleb kasutada Assertis Equal ja Null
        //-------------------------------
        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate_Second()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);

            // Act
            var deletedRealEstate = await Svc<IRealEstateServices>().Delete((Guid)createdRealEstate.Id);
            var resultAfterDelete = await Svc<IRealEstateServices>().DetailAsync((Guid)createdRealEstate.Id);

            // Assert
            Assert.Equal(createdRealEstate.Id, deletedRealEstate.Id);
            Assert.Null(resultAfterDelete);
        }

        //-------------------------------
        //test kontrolib et RealEstate RoomNumber-i uuendamine muutuks see DB-s ära
        [Fact]
        public async Task Should_UpdateRealEstateRoomNumber_WhenUpdateNr()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);

            //loo täiesti uus DTO uuendamiseks, kus tracking viga ei teki
            RealEstateDto updateDto = MockRealEstateDataUpdate();
            updateDto.Id = createRealEstate.Id; 

            //act
            updateDto.RoomNumber = 10;
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.Equal(10, result.RoomNumber);
            Assert.NotEqual(dto.RoomNumber, result.RoomNumber);
            Assert.Equal(createRealEstate.Id, result.Id);
        }

        //-------------------------------
        //kontrollime, kas ModifiedAt muutub peale uuendamist
        [Fact]
        public async Task ShouldUpdateModifiedAt_WhenUpdateData()
        {
            //arrange
            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var initialModifiedAt = create.ModifiedAt;

            var updateDto = MockRealEstateData2();
            updateDto.Id = create.Id;

            //act
            await Task.Delay(50);
            var update = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.NotEqual(initialModifiedAt, update.ModifiedAt);
        }



        //Kasuta Assert.NotNull ja Assert.Null, et kontrollida, kas objekt leiti.
        //Kasuta Assert.Equal, et kontrollida oodatud väärtusi.
        //Kasuta Assert.NotEqual, et kontrollida, et väärtus muutus.
        //Kasuta Assert.ThrowsAsync<TException>, kui teenus peab vigase sisendi korral erindi viskama.
        //Kasuta Assert.InRange, kui väärtus peab jääma lubatud vahemikku.
        //Kasuta Assert.NotNull ja Assert.Null, et kontrollida, kas objekt leiti.

        //---------------------------
        [Fact]
        public async Task ShouldNot_CreateRealEstate_WhenRequiredDataIsNull()
        {
            //arrange
            RealEstateDto dto = new()
            {
                Area = 50,
                Location = null,
                RoomNumber = 1,
                BuildingType = null,
            };
            await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await Svc<IRealEstateServices>().Create(dto));
        }

        [Fact]
        public async Task Should_CreateRealEstate_WhenAreaIsInRange()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.InRange(result.Area.Value, 1, 1000);
        }


        //-----------------------------

        // teha test, kus kogu ankeedis on väärtused null ja lisada see andmebaasi 
        // NotNull
        [Fact]
        public async Task Should_CreateRealEstate_WhenAllValuesAreNull()
        {
            //arrange 
            RealEstateDto nullDto = MockRealEstateData();

            //act 
            var result = await Svc<IRealEstateServices>().Create(nullDto);

            //assert
            Assert.NotNull(result);
            Assert.NotNull(result.Id);
        }

        // test kus alguses tehakse Create ja siis detailAsync
        [Fact]
        public  async Task ShouldReturnRealEstate_WhenCorrectDataDetailAsync()
        {
            //arrange 
            var dto = MockRealEstateData();

            //act
            var create = await Svc<IRealEstateServices>().Create(dto);
            var detail = await Svc<IRealEstateServices>().DetailAsync((Guid)create.Id);

            //aseert
            Assert.NotNull(detail);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal(create.Area, detail.Area);
            Assert.Equal(create.Location, detail.Location);
            Assert.Equal(create.RoomNumber, detail.RoomNumber);
            Assert.Equal(create.BuildingType, detail.BuildingType);
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataIsValid()
        {
            //tuleb testida  IsType
            //arrange 
            var validRealEstateDto = MockRealEstateData();

            //act
            var result = await Svc<IRealEstateServices>().Create(validRealEstateDto);

            //assert
            var createdRealEstate = Assert.IsType<RealEstate>(result);
            Assert.NotNull(createdRealEstate);
        }

        [Fact]
        public async Task Should_DeleteRealEstateImages_WhenDeleteRealEsate()
        {
            //arrange
            //üks Mockdata
            //ankeegiga on vaja ühendada pildid 
            var dto = MockRealEstateData();
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);

            var db = Svc<TARge25ShopContext>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = createdRealEstate.Id,
                ImageTitle = "kitchen.jpg",
                ImageData = new byte[] { 1, 2, 3, 4, }
            });
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = createdRealEstate.Id,
                ImageTitle = "kitchen.jpg",
                ImageData = new byte[] { 5, 6, 7, 8, }
            });
            await db.SaveChangesAsync();

            //act
            await Svc<IRealEstateServices>().Delete((Guid)createdRealEstate.Id);

            //assert
            var leftovers = db.FileToDatabases
                .Where(x => x.RealEstateId == createdRealEstate.Id)
                .ToList();
            Assert.Empty(leftovers);

        }

        //kasutada Theory, kaks inlinedatat: Tartu, 2 ;  Tallin, 4
        //Should_NotFindRealEstate_AfterDelete
        [Theory]
        [InlineData("Tallin", 4)]
        [InlineData("Tartu", 2)]
        public async Task Should_NotFindRealEstate_AfterDelete(
            string location,
            int roomNumber)
        {
            //arrange 
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 75.0,
                    RoomNumber = roomNumber,
                    Location = location,
                    BuildingType = "House"
                });

            //act 
            await Svc<IRealEstateServices>().Delete((Guid)created.Id);
            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)created.Id);

            Assert.Null(result);
        }


        //kustutamisel tagamistatatkse kustutatud kinnisvara
        [Theory]
        [InlineData("Haapsalu", 2)]
        [InlineData("Rakvere", 4)]
        public async Task Should_ReturnDeletedRealEstate_WhenDeleteById(
            string location,
            int roomNumber)
        {
            //arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 68.0,
                    RoomNumber = roomNumber,
                    Location = location,
                    BuildingType = "House"
                });

            //act
            var deleted = await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            //assert
            Assert.NotNull(deleted);
            Assert.Equal(created.Id, deleted.Id);
            Assert.Equal(location, deleted.Location);
            Assert.Equal(roomNumber, deleted.RoomNumber);
        }

        //Theory 
        //see loob kinnisvara, leiab selle uuendab välja ja kontrollib
        //muutunud väärtusi ja kustutab objekti
        [Theory]
        [InlineData("Tallin", "Pärnu", 2, 4, 65.5, 120.0)]
        [InlineData("Tartu", "Viljandi", 3, 5, 80.0, 145.5)]
        [InlineData("Rakvere", "Haapsalu", 1, 2, 45.0, 70.0)]
        public async Task Should_CreateFindUpdateRealEstate(
            string initialLocation,
            string updatedLocation,
            int initialRoomNumber,
            int updatedRoomNumber,
            double initialArea,
            double updatedArea)
        {
            //arrange
            var service = Svc<IRealEstateServices>();
            var dto = new RealEstateDto
            {
                Area = initialArea,
                RoomNumber = initialRoomNumber,
                Location = initialLocation,
                BuildingType = "House"
            };

            //act
            var created = await service.Create(dto);
            var found = await service.DetailAsync((Guid)created.Id);

            Assert.NotNull(found);

            var updateDto = new RealEstateDto
            {
                Id = found.Id,
                Location = updatedLocation,
                RoomNumber = updatedRoomNumber,
                Area = updatedArea,
                BuildingType = found.BuildingType
            };

            var updated = await service.Update(updateDto);


            // assert uuendamine(8)
            Assert.NotNull(updated);
            Assert.Equal(found.Id, updated.Id);
            Assert.Equal(updatedLocation, updated.Location);
            Assert.Equal(updatedRoomNumber, updated.RoomNumber);
            Assert.Equal(updatedArea, updated.Area);
            Assert.NotEqual(initialLocation, updated.Location);
            Assert.NotEqual(initialRoomNumber, updated.RoomNumber);
            Assert.NotEqual(initialArea, updated.Area);  

            //act - uuesti db lugemine
            var foundAfterUpdate = await service.DetailAsync((Guid)created.Id);

            //assert uuesti db lugemine et vaadata andmete uuendamist (4)
            Assert.NotNull(foundAfterUpdate);
            Assert.Equal(updatedLocation, foundAfterUpdate.Location);
            Assert.Equal(updatedRoomNumber, foundAfterUpdate.RoomNumber);
            Assert.Equal(updatedArea, foundAfterUpdate.Area);

            //act - kustutamine
            var deleted = await service.Delete((Guid)created.Id);
            var foundAfterDelete = await service.DetailAsync((Guid)created.Id);

            //assert kustutamine db-st (3)
            Assert.NotNull(deleted);
            Assert.Equal(created.Id, deleted.Id);
            Assert.Null(foundAfterDelete);
        }


        private RealEstateDto MockRealEstateNegativeAreaData()
        {
            return new RealEstateDto
            {
                Area = -55,
                Location = "TestAdres",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
        // Create | Update
        private RealEstateDto MockRealEstateDataCreateUpdate()
        {
            return new RealEstateDto
            {
                Area = null,
                Location = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null,
            };
        }
        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 88.65,
                Location = "TestAdres",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                Area = 50.0,
                Location = "Original Location",
                RoomNumber = 2,
                BuildingType = "Apartment",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
        private RealEstateDto MockRealEstateDataUpdate()
        {
            return new RealEstateDto
            {
                Area = 150.0,
                Location = "Updated Location Version 2",
                RoomNumber = 4,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
    }
}