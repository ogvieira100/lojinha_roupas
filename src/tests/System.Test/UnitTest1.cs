namespace System.Test
{

    public class ClientDto
    {
        public int Id { get; set; }

        public bool Active { get; set; }
    }


    public class CommandRequest {

        public int Id { get; set; }

      

    }
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {

            //Arrange

            var clientsBase = new List<ClientDto>  
            {
              new ClientDto { Id = 1, Active = true },
              new ClientDto { Id = 2, Active = false },
              new ClientDto { Id = 3, Active = true },
              new ClientDto { Id = 4, Active = false },
              new ClientDto { Id = 5, Active = false }
            };

            var commandRequests = new List<CommandRequest>
            {
                new CommandRequest { Id = 1 },
                new CommandRequest { Id = 2 },
                new CommandRequest { Id = 3 },
                new CommandRequest { Id = 4 },
                //new CommandRequest { Id = 5 },
                new CommandRequest { Id = 6 }
            };  

            //Act

            var diffAdd = commandRequests.Select(x => x.Id).Except(clientsBase.Select(x => x.Id)).ToList(); 
            var diffDelete = clientsBase.Where(x=>x.Active).Select(x => x.Id).Except(commandRequests.Select(x => x.Id)).ToList();  

            var diffActive = commandRequests.Select(x => x.Id)
                                            .Intersect(clientsBase.Where(x => !x.Active)
                                            .Select(x => x.Id)).ToList();


            //Assert
            Assert.Equal(1, diffAdd.Count); // Espera que haja 1 ID a mais nos comandos 
            Assert.Equal(0, diffDelete.Count); // Espera que haja 2 IDs a menos nos clientes ativos
            Assert.Equal(2, diffActive.Count); // Espera que haja 2 IDs ativos que estão inativos nos clientes base

        }
    }
}
