using BookFair.Core.DAO;

namespace BookFair.Core.Services;

public class BookFairContext
{
    public AddressDAO AddressDao { get; }
    public AuthorDAO AuthorDao { get; }
    public BookDAO BookDao { get; }
    public VisitorDAO VisitorDao { get; }
    public PurchaseDAO PurchaseDao { get; }
    public PublisherDAO PublisherDao { get; }
    public BookAuthorDAO BookAuthorDao { get; }
    public WishlistItemDAO WishlistItemDao { get; }
    public LinkService LinkService { get; }
    public PublisherService PublisherService { get; }

    public BookFairContext()
    {
        AddressDao = new AddressDAO();
        AuthorDao = new AuthorDAO();
        BookDao = new BookDAO();
        VisitorDao = new VisitorDAO();
        PurchaseDao = new PurchaseDAO();
        PublisherDao = new PublisherDAO();
        BookAuthorDao = new BookAuthorDAO();
        WishlistItemDao = new WishlistItemDAO();

        LinkService = new LinkService(AddressDao, AuthorDao, BookDao, VisitorDao,
            PurchaseDao, PublisherDao, BookAuthorDao, WishlistItemDao);
        PublisherService = new PublisherService(PublisherDao, AuthorDao, BookDao);

        LinkService.LinkAll();
    }
}