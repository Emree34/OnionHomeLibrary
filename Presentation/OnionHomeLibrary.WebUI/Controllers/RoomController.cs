using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionHomeLibrary.Application.DTOClasses;
using OnionHomeLibrary.Application.ManagerInterfaces;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Rooms.RequsetModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Rooms.ResponseModels;

namespace OnionHomeLibrary.WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        IRoomManager _roomManager;
        IMapper _mapper;

        public RoomController(IRoomManager roomManager, IMapper mapper)
        {
            _roomManager = roomManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> RoomList()
        {
            List<RoomDto> values = await _roomManager.GetAllAsync();
            List<RoomResponseModel> rooms = _mapper.Map<List<RoomResponseModel>>(values);
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoom(int id)
        {
            RoomDto value = await _roomManager.GetByIdAsync(id);
            RoomResponseModel room = _mapper.Map<RoomResponseModel>(value);
            return Ok(room);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom(RoomResponseModel room) 
        {
            RoomDto r = _mapper.Map<RoomDto>(room);
            await _roomManager.CreateAsync(r);
            return Ok("Ekleme işlemi basarılıdır.");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateRoom(UpdateRoomRequestModel room) 
        {
            RoomDto r = _mapper.Map<RoomDto>(room);
            await _roomManager.UpdateAsync(r);
            return Ok("Güncelleme işlemi basarılıdır.");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteRoom(int id) 
        {
            string mesaj = await _roomManager.HardDeleteAsync(id);
            return Ok(mesaj);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> SoftDeleteRoom(int id)
        {
            await _roomManager.SoftDeleteAsync(id);
            return Ok("Pasife Çekilmiştir.");
        }
    }
}
