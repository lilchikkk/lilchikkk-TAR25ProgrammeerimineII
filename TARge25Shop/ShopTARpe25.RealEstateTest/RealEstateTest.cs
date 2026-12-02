using Microsoft.AspNetCore.Http.HttpResults;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;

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
            var updateDto = MockRealEstateData2();
            updateDto.Id = create.Id;

            //act
            var update = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);
        }


        //Kasuta Assert.NotNull ja Assert.Null, et kontrollida, kas objekt leiti.
        //Kasuta Assert.Equal, et kontrollida oodatud väärtusi.
        //Kasuta Assert.NotEqual, et kontrollida, et väärtus muutus.
        //Kasuta Assert.ThrowsAsync<TException>, kui teenus peab vigase sisendi korral erindi viskama.
        //Kasuta Assert.InRange, kui väärtus peab jääma lubatud vahemikku.
        //Kasuta Assert.NotNull ja Assert.Null, et kontrollida, kas objekt leiti.

        //---------------------------
        // 1
        [Fact]
        public async Task Should_ReturnRealEstate_WhenIdExists()
        {
            //arrange
            var created = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act
            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)created.Id);

            //assert
            Assert.NotNull(result);
        }

        //---------------------------
        //2
        [Fact]
        public async Task Should_ReturnNull_WhenIdDoesNotExist()
        {
            //arrange
            var nonExistentId = Guid.NewGuid();

            //act
            var result = await Svc<IRealEstateServices>().DetailAsync(nonExistentId);

            //assert
            Assert.Null(result);
        }

        //--------------------------
        //3
        [Fact]
        public async Task Should_CreateRealEstate_WithExpectedValues()
        {
            //arrange
            var dto = MockRealEstateData();

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.Equal(dto.Location, result.Location);
            Assert.Equal(dto.RoomNumber, result.RoomNumber);
            Assert.Equal(dto.BuildingType, result.BuildingType);
        }

        //---------------------------
        //4
        [Fact]
        public async Task Should_UpdateModifiedAt_WhenUpdateData()
        {
            //arrange
            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var updateDto = MockRealEstateData2();
            updateDto.Id = create.Id;

            //act
            var update = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);
        }

        //--------------------------
        //5
        [Fact]
        public async Task Should_ThrowException_WhenCreateWithNullDto()
        {
            //arrange
            RealEstateDto nullDto = null;

            //act & assert
            await Assert.ThrowsAsync<NullReferenceException>(() => Svc<IRealEstateServices>().Create(nullDto));
        }

        //----------------------------
        //6
        [Fact]
        public async Task Should_HaveValidAreaRange_WhenCreated()
        {
            //arrange
            var dto = MockRealEstateData();

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.InRange((double)result.Area, 1.0, 10000.0);
        }

        //-----------------------------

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