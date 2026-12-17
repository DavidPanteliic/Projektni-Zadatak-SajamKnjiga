// Source: OISISI, Vezbe 7, MVCExample/CRUDExample/Controller/VehicleController.cs
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Services;

namespace BookFair.Core.Controllers;

public class PublisherController
{
    private readonly PublisherDAO _publisherDao;

    public PublisherController(BookFairContext context)
    {
        _publisherDao = context.PublisherDao;
    }

    public List<Publisher> GetAllPublishers()
    {
        return _publisherDao.GetAllPublishers();
    }

    public Publisher? GetPublisherById(int id)
    {
        return _publisherDao.GetPublisherById(id);
    }
}
