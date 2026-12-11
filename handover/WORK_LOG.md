# Nhật ký tiếp nối

Chỉ ghi kết quả và thay đổi ngữ cảnh có ích; không sao chép toàn bộ hội thoại hoặc tool output.

## 2026-12-05 — Khởi tạo đợt bàn giao và cơ chế checkpoint

- Yêu cầu: tổng hợp A–J từ dự án thật, không sửa source; người dùng bổ sung nhu cầu lưu ngữ cảnh sau mỗi yêu cầu vì agent cũ có thể hết token/quota trước khi tóm tắt.
- Phát hiện: HEAD `d1a4e9a`; source và cấu hình đã có diff trước khi kiểm tra. Có chat cũ tên `Rebuild dự án` liên quan đến cùng workspace.
- Đã làm: kiểm kê, đọc quy ước, tạo `AGENTS.md` và checkpoint ban đầu.
- Chưa làm: chưa hoàn tất bộ tài liệu, chưa chạy kiểm thử chức năng hay xác minh hạ tầng.
- Tiếp theo: phân tích source/tài liệu/hội thoại, soạn tài liệu có dẫn chứng, kiểm tra tính toàn vẹn.

## 2026-12-05 — Hoàn thiện skill lưu ngữ cảnh; trả lời tiến độ

- Người dùng hỏi tiến độ build skill; ưu tiên hoàn thiện phần duy trì ngữ cảnh trong mục tiêu bàn giao đang làm.
- Tạo skill nguồn `handover/skills/context-checkpoint/SKILL.md`; cài vào `.agents/skills/context-checkpoint/SKILL.md` sau khi thao tác ghi thư mục bảo vệ được phê duyệt. Đối chiếu SHA-256 hai bản giống nhau.
- Tạo tài liệu quy trình, chỉ mục tiếp nhận và danh sách câu hỏi; thêm đường dẫn skill vào `AGENTS.md`.
- Validator chính thức bị chặn do thiếu `PyYAML`; kiểm tra thay thế chỉ xác nhận cấu trúc cơ bản, không thay cho đánh giá hành vi trong chat mới. Hook tự động chưa cài.
- Bổ sung bằng chứng build cô lập đạt 0 lỗi/0 cảnh báo; không chạy app hoặc kết nối dịch vụ. Sửa số bảng `db.sql` thành 24; không gán sự cố DLL khóa trong lịch sử cho lần build đầu của đợt kiểm tra.
- Còn lại: hoàn tất kiểm tra source/hội thoại và bộ tài liệu A–J; kiểm tra liên kết, secrets và hash source. Không báo toàn bộ bàn giao đã xong.

## 2026-12-05 — Hoàn tất bộ bàn giao, kiểm tra chất lượng

- Tạo đủ 10 tài liệu A–J, runbook, phụ lục 119 action/28 controller, schema 25 entity/24 DDL tables, DTO/ViewModel contracts; chỉ mục, hướng dẫn tiếp nhận, verification và inventory baseline.
- Đọc các page chat cũ đến đầu; ghi quyết định user, báo cáo lịch sử, phương án đã thay/gỡ và giới hạn item/ảnh chưa truy xuất toàn bộ.
- Ghi lỗi JobReports, registration ADMIN, Employer OTP, hub auth, CSRF/Bearer, schema, CV retention, email và wiring thiếu. Không sửa source hoặc tự thực thi backlog đề xuất.
- Kiểm tra cuối đạt: 130 liên kết nội bộ, đủ A–J, 119 endpoint rows; không thấy secrets đã biết/pattern trong file mới; hash 442 file baseline không thay đổi/xóa; bản skill cài giống nguồn. Hai đường dẫn rút gọn trong AGENTS được sửa thành đầy đủ.
- Công cụ link check ban đầu có lỗi unpack và lần tiếp theo phát hiện đường dẫn AGENTS rút gọn; đã sửa công cụ/đường dẫn rồi chạy lại đạt. Đây là lỗi soạn tài liệu/kiểm tra, không phải lỗi sản phẩm.
- Validator skill chính thức vẫn thiếu PyYAML cả Python hệ thống và bundled runtime. Catalog đã nhận skill; chưa có hook hoặc kiểm thử hành vi chat mới.
- Build cô lập trước đó đạt, không chạy lại khi chỉ sửa docs. Không HTTP/E2E, không seed/external services, không commit/push.
- Trạng thái cuối: tài liệu bàn giao đã hoàn tất với giới hạn được ghi rõ; chờ yêu cầu phát triển mới. Các câu hỏi cần xác nhận ở OPEN_QUESTIONS, không bị biến thành quyết định đã thống nhất.

## 2026-12-05 — Làm rõ phạm vi skill

- Người dùng hỏi skill local hay global. Bản cài của đợt này ở `.agents/skills/context-checkpoint/SKILL.md` trong repository; không cài vào thư mục skill toàn cục.
- Các chat mở cùng dự án có thể sử dụng; không tự áp dụng quy trình này cho mọi dự án Codex. Chưa có yêu cầu cài global, không thay cấu hình hoặc sao chép ra ngoài workspace.

## 2026-12-05 — Bắt đầu kiểm tra nghiệp vụ Admin

- Yêu cầu mới: recheck tất cả chức năng/nghiệp vụ Admin để xác định lỗi.
- Đọc controller Dashboard, EmployerRequest, JobApproval, UserManage, JobReport cùng model/repository/views/modals và tài liệu nghiệp vụ.
- Giữ nguyên source/diff có sẵn. Chưa thấy listener local 50992/50993; chưa khởi động web/seed hoặc thay dữ liệu thật.
- Tiếp theo: đối chiếu state/permission và UI; tạo kiểm thử action bằng repository/email giả để tái hiện lỗi, sau đó lập báo cáo đầy đủ.

## 2026-12-05 — Hoàn tất recheck Admin

- Tạo `Docs/reviews/admin-2026-12-05/REPORT.md`, `TEST_RESULTS.md`, hai JSON kết quả và harness độc lập (không thêm solution, không sửa source sản phẩm).
- Chạy 80 ca C#/Razor: 49 PASS, 31 FAIL theo kỳ vọng, 0 ERROR; nhóm thành lỗi và khác biệt đặc tả. Thêm 4 kiểm tra cú pháp handler: 2 PASS thường, 2 FAIL tên company/job có newline.
- Tái hiện 7 nhóm ưu tiên P1: self-registration ADMIN; JobReports null; Employer mở lại tin bị Admin khóa; khóa company không ngăn search/apply; verify/approve xóa BLOCKED của user; thiếu revoke refresh khi logout/password/ban; Employer OTP trước duyệt bị chặn.
- Ghi 9 nhóm P2 về license UI, JS encoding, report replay/state, company state, admin reopen, email trước commit/lặp, owner mismatch, validation và CSRF review; tách khác biệt docs và rủi ro SQL chưa xác nhận.
- 5 compiled Razor view render đạt với dữ liệu giả. Harness ban đầu thiếu imports/nhầm overload và setup DataProtection/route context; đã sửa harness và chạy lại, không tính các lỗi setup là lỗi sản phẩm.
- Script chạy lại trong repo `harness/run-audit.ps1` được thực thi thành công; build Web/references+harness đạt 0 warning/error và tái lập cùng kết quả. Script exit 0 chỉ là thực thi audit thành công, không phải regression đạt hết.
- So sánh 226 file C#/Razor sản phẩm với baseline audit: 0 thay đổi. Kiểm links báo cáo và secret scan theo cấu hình thực không có phát hiện. Không start server/seed/query SQL/gửi SMTP/MinIO/mutation thật, không commit/push.
- Trạng thái: audit hoàn tất, lỗi chưa sửa; chờ yêu cầu tiếp theo. Kỳ vọng nghiệp vụ còn mâu thuẫn và schema thật cần được xác nhận khi sửa.

## 2026-12-07 — Tinh chỉnh layout cho cả 3 Area & lưu 2 file kế hoạch

- Lưu `Docs/Admin_Dashboard_Analytics_Plan.md` và `Docs/Company_Verification_Optimization_Plan.md`.
- Tinh chỉnh `RMS.Web/Views/Shared/_PortalLayout.cshtml` (layout dùng chung cho `_AdminLayout.cshtml`, `_EmployerLayout.cshtml`, `_CandidateLayout.cshtml`): mở rộng container từ `max-w-7xl` (1280px) lên `max-w-[1600px]` với padding responsive `px-4 sm:px-6 lg:px-8` và giảm khoảng đệm dọc/ngang (`py-6`, `gap-6`) ở Header, Main Container và Footer để giảm khoảng trắng dư 2 bên và tăng không gian cho phần nội dung chính.
- Đã build `RMS.Web/RMS.Web.csproj --no-restore` (0 warning, 0 error) và khởi động lại server `RMS.Web` (`https://localhost:50992` / `http://localhost:50993`).

## 2026-12-07 — Đổi màu chủ đạo Area Admin sang Indigo

- Đổi theme màu chủ đạo của Area Admin từ đỏ (`rose`/`red`/`#991b1b`) sang **Indigo** (`indigo-600`/`indigo-700`/`#4338ca`) trong `_PortalLayout.cshtml` và các view Admin (`Dashboard/Index.cshtml`, `EmployerRequest/Index.cshtml`, `JobApproval/Index.cshtml`, `JobReport/Index.cshtml`, `UserManage/Index.cshtml`, `Employers.cshtml`, `Candidates.cshtml`, `Detail.cshtml`).
- Giữ nguyên màu `rose`/`red` cho các trạng thái/hành động cảnh báo thực sự (Đăng xuất, Khóa tài khoản, Từ chối, Báo cáo lừa đảo, `TempData["ErrorMessage"]`).

## 2026-12-07 — Triển khai phân trang đồng bộ trên toàn dự án

- Tạo `RMS.Web/Models/PaginationViewModel.cs`, `RMS.Web/Helpers/PaginationHelper.cs`, `RMS.Web/ViewComponents/PaginationViewComponent.cs` và `RMS.Web/Views/Shared/Components/Pagination/Default.cshtml` (giữ nguyên toàn bộ query string lọc/tìm kiếm, chỉ thay tham số `page`, hỗ trợ màu theme `emerald`/`indigo`/`blue`).
- **Public:** Cập nhật `JobFilterDto` (`TotalCount`), `JobService.SearchPublicJobsAsync`, `JobController.Index`, `CompanyController.Index` và các View tương ứng (`Views/Job/Index.cshtml`, `Views/Company/Index.cshtml`).
- **Admin Area:** Phân trang `EmployerRequestController.Index`, `JobReportController.Index`, `JobApprovalController.Index`, `UserManageController.{Index,Employers,Candidates}` và 6 Views tương ứng.
- **Employer Area:** Phân trang `JobController.{Index,Candidates}`, `ApplicationController.Index`, `FollowersController.Index`, `MemberController.Index` và 5 Views tương ứng.
- **Candidate Area:** Phân trang `DashboardController.{AppliedJobs,SavedJobs,FollowedCompanies}` và 3 Views tương ứng.

## 2026-12-07 — Soạn kế hoạch Quản lý Đề xuất (Top/Section) & Subscription NTD

- Soạn bản kế hoạch đầy đủ tại artifact `admin_curation_and_subscription_plan.md` gồm 3 Phase: (1) Admin Curation (quản lý `PlacementSections`, `JobPlacements`, `CompanyPlacements` cho Trang chủ & `/Job`, `/Company`), (2) Hệ thống gói `SubscriptionPlans`, `CompanySubscriptions`, `SubscriptionTransactions`, `JobBoostLogs` & nút Đẩy Top cho NTD, (3) Tự động hóa hạ Top/hết hạn gói & KPI doanh thu Admin Dashboard. Chờ người dùng duyệt để triển khai.

## 2026-12-07 — Triển khai toàn bộ kế hoạch Admin Curation (Top/Section) & Employer Subscription

- **Core & DAL:** Tạo 7 entities (`PlacementSection`, `JobPlacement`, `CompanyPlacement`, `SubscriptionPlan`, `CompanySubscription`, `SubscriptionTransaction`, `JobBoostLog`), cập nhật `IUnitOfWork`, `AppDbContext`, `UnitOfWork`, và `DbSeeder` (tạo bảng idempotent + seed 5 `PlacementSections` và 3 `SubscriptionPlans`: `FREE`, `PRO`, `ENTERPRISE`).
- **BLL & Background Service:** Tạo `CurationService`, `SubscriptionService`, `SubscriptionMaintenanceHostedService` (tự động hết hạn Placement/Subscription mỗi 1 giờ) và cập nhật Ranking Engine trong `HomeController`, `CompanyController`, `JobService`.
- **Admin Area:** Thêm menu & các trang `/Admin/Curation`, `/Admin/SubscriptionPlan`, `/Admin/CompanySubscription` và tích hợp dải KPI Subscription vào `/Admin/Dashboard`.
- **Employer Area:** Thêm menu `/Employer/Subscription` (xem gói, đăng ký nâng cấp VietQR, lịch sử giao dịch/Boost) và nút **Đẩy Top** trên từng tin `PUBLISHED` ở `/Employer/Job`.
- **Kiểm tra:** `dotnet build RMS.Web\RMS.Web.csproj --no-restore` (0 warning, 0 error); chạy server trên `https://localhost:50992` / `http://localhost:50993`; HTTP smoke test `/`, `/Job`, `/Company` đạt `200 OK`.

## 2026-12-09 — Lưu file Admin_Curation_And_Subscription_Plan.md

- Lưu bản sao artifact `admin_curation_and_subscription_plan.md` vào `Docs/Admin_Curation_And_Subscription_Plan.md` (17,214 bytes).

## 2026-12-09 — Bỏ khối avatar/tên ở đầu sidebar _PortalLayout.cshtml

- Xóa khối `<div class="mb-6 px-3 flex flex-col items-center border-b border-slate-100 pb-6">...</div>` trong `RMS.Web/Views/Shared/_PortalLayout.cshtml` để menu sidebar gọn hơn.

## 2026-12-09 — Cho phép cuộn độc lập trên sidebar _PortalLayout.cshtml

- Thêm `md:sticky md:top-24 md:max-h-[calc(100vh-7rem)] md:overflow-y-auto` cho container sidebar trong `RMS.Web/Views/Shared/_PortalLayout.cshtml` để cuộn được menu sidebar độc lập với phần content chính.

## 2026-12-09 — Chuyển popup Curation thành trang Create & nâng cấp Dropdown Remote Search

- Nâng cấp `DropdownViewModel` (`RMS.Web/ViewModels/UIComponents.cs`) và `RMS.Web/Views/Shared/Components/Dropdown/Default.cshtml` hỗ trợ `RemoteUrl` (debounce 250ms, fetch JSON theo từ khóa, chỉ nạp trước tối đa 20 mục để xử lý dữ liệu lớn).
- Chuyển 2 popup đề xuất ở `/Admin/Curation` thành 2 trang Create riêng: `/Admin/Curation/CreateJob` (`CreateJob.cshtml`) và `/Admin/Curation/CreateCompany` (`CreateCompany.cshtml`), kèm API `/Admin/Curation/SearchJobs` và `/Admin/Curation/SearchCompanies`.
- Thay toàn bộ `<select>` HTML ở `Curation/Index.cshtml`, `CreateJob.cshtml`, `CreateCompany.cshtml` bằng `<vc:dropdown>`.

## 2026-12-09 — Sửa lỗi escape JSON trong Dropdown RemoteUrl

- Sửa `RMS.Web/Views/Shared/Components/Dropdown/Default.cshtml`: tách `initialItemsJson` ra thẻ `<script type="application/json" id="@(id)_init">` và parse trong `init()` thay vì nhúng trực tiếp chuỗi JSON chứa dấu `"` vào thuộc tính `x-data="..."`.

## 2026-12-10 — Phân trang 4 section trên Trang chủ (9 việc làm / 6 công ty mỗi trang)

- Cập nhật `HomeController.cs`: bỏ giới hạn cắt ngắn ở `BestJobs`, `AttractiveJobs`, `TopCompanies`, `SpotlightLogos` để các section có đủ dữ liệu phân trang (vẫn ưu tiên thứ tự `PlacementSections` lên đầu).
- Cập nhật `Views/Home/Index.cshtml`, `Views/Shared/Components/HomeTopBrands/Default.cshtml`, và `wwwroot/js/home.js`: bổ sung điều hướng phân trang (`prev`/`next`/`page-indicator`) cho cả 4 section (`Việc làm tốt nhất`: 9/trang, `Việc làm hấp dẫn`: 9/trang lưới `xl:grid-cols-3`, `Thương hiệu lớn tiêu biểu`: 6/trang, `Nhà tuyển dụng nổi bật`: 6/trang), giữ nguyên bộ lọc theo chip/ngành nghề.

## 2026-12-10 — Gộp Nhãn & Màu nhãn thành 3 cấp độ mặc định cho Curation + hiển thị trên Card

- Gộp trường Nhãn & Màu nhãn trong `CreateJob.cshtml` (`HOT|rose`, `TOP|amber`, `ĐỀ XUẤT|indigo`) và `CreateCompany.cshtml` (`TOP BRAND|amber`, `VIP PARTNER|indigo`, `NỔI BẬT|emerald`) dùng `<vc:dropdown>`.
- Cập nhật `CurationController.cs` parse `badgePreset`, cập nhật `JobCardModel`, `JobCard/Default.cshtml`, `CompanyCardModel`, `CompanyCard/Default.cshtml` và `HomeController.cs` để hiển thị đúng nhãn và màu sắc theo từng cấp độ đề xuất.

## 2026-12-10 — Khóa sửa inline ở Curation/Index & tái sử dụng trang Create làm Edit

- Khóa cột `Ưu tiên / Nhãn` trong `Curation/Index.cshtml` thành dạng chỉ đọc (badge) và thêm nút `Sửa` dẫn sang `/Admin/Curation/EditJob/{id}` và `/Admin/Curation/EditCompany/{id}`.
- Thêm `UpdateJobPlacement` và `UpdateCompanyPlacement` vào `CurationService.cs`, thêm `EditJob`/`EditCompany` (GET + POST) vào `CurationController.cs`, tái sử dụng `CreateJob.cshtml` & `CreateCompany.cshtml` (đổi tiêu đề và nút submit thành `Cập nhật` khi ở chế độ Edit).

## 2026-12-10 — Thêm chức năng CRUD Danh mục Việc làm (chỉ Admin)

- Tạo `RMS.BLL/DTOs/CategoryDtos.cs` và `RMS.BLL/Services/CategoryService.cs` (`ICategoryService` + `CategoryService`: kiểm tra trùng tên, kiểm tra ràng buộc khóa ngoại JobCategories/JobAlerts/CareerExpectations trước khi xóa).
- Tạo `RMS.Web/Areas/Admin/Controllers/CategoryController.cs` (`[Area("Admin")]`, `[Authorize(Roles = "ADMIN,Admin")]`) và 2 views `Index.cshtml`, `Create.cshtml` (dùng chung cho Create & Edit).
- Thêm menu `Danh mục Việc làm` (`/Admin/Category`) vào `_PortalLayout.cshtml` và bỏ lọc cứng `"Back end"` ở `HomeController.cs`.

## 2026-12-10 — Triển khai Sub-categories (Phương án B: tách bảng riêng) & đồng bộ toàn hệ thống

- **Core, DAL & Seeder:** Tạo `SubCategory.cs`, `JobSubCategory.cs`; thêm `SubCategoryId`/`DesiredSubCategoryId` vào `CandidateJobAlert` & `CandidateCareerExpectation`; cập nhật `IUnitOfWork`, `AppDbContext`, `UnitOfWork`; cập nhật `DbSeeder.cs` tự tạo bảng `SubCategories`, `Job_SubCategories` + cột FK và seed 12 nhóm ngành lớn cùng bộ Sub-categories bao quát thị trường tuyển dụng.
- **BLL:** Mở rộng `CategoryService` (CRUD Sub-category, kiểm tra ràng buộc xóa), `JobService` (lưu/sửa/lọc/hiển thị `JobSubCategories`), `CareerExpectationService` (`DesiredSubCategoryId`), `JobAlertService` (`SubCategoryId` matching).
- **Admin:** Tạo `SubCategoryController.cs` + Views `Index.cshtml` & `Create.cshtml` (chỉ Admin `[Authorize(Roles = "ADMIN,Admin")]`), thêm menu `Sub-categories` trong `_PortalLayout.cshtml` và cột số Sub-categories ở `Category/Index.cshtml`.
- **Employer, Candidate & Public:** Cập nhật `EmployerJobForm` (chọn nhiều Sub-categories theo nhóm ngành), `Views/Job/Index.cshtml` & `Detail.cshtml`, `Candidate/Profile/Index.cshtml` (chọn `DesiredSubCategoryId`), `JobAlert/Create.cshtml` (chọn `SubCategoryId`).

## 2026-12-10 — Gộp trang quản lý Danh mục & Sub-categories thành 1 trang (/Admin/Category)

- Gộp 2 mục menu sidebar Admin (`Danh mục Việc làm` và `Sub-categories`) thành 1 mục duy nhất `Danh mục & Sub` (`/Admin/Category`) trong `_PortalLayout.cshtml`.
- Thiết kế lại `CategoryController.cs` + `Areas/Admin/Views/Category/Index.cshtml` thành giao diện 2 Tab (`Danh mục chính` và `Sub-categories`), hỗ trợ lọc theo Danh mục cha, tìm kiếm, phân trang và các trang `Create`/`Edit`/`CreateSub`/`EditSub` (`CreateSub.cshtml`).
- Redirect `/Admin/SubCategory` về `/Admin/Category?tab=subcategories`.

## 2026-12-10 — Tạo trang Detail cho Danh mục & sửa lỗi /Admin/Category/Create

- Sửa lỗi không truy cập được `/Admin/Category/Create` (do tham chiếu `<partial name="_ValidationScriptsPartial" />` không tồn tại trong project) ở `Category/Create.cshtml`, `Category/CreateSub.cshtml`, `SubCategory/Create.cshtml`.
- Bỏ nút `[Thêm Sub-category]` trên header `Category/Index.cshtml`.
- Tạo trang `/Admin/Category/Detail/{id}` (`Detail.cshtml` + action `Detail` trong `CategoryController.cs`) cho phép chỉnh sửa trực tiếp `Name`/`Description` của Danh mục và thêm/sửa/xóa `Sub-categories` trực thuộc ngay tại trang Detail.

## 2026-12-10 — Bỏ cột Thao tác ở Category/Index & cho click cả dòng vào Detail

- Xóa cột `Thao tác` (và nút `Chi tiết`) ở bảng Danh mục chính trong `Areas/Admin/Views/Category/Index.cshtml`, chuyển cả dòng `<tr>` thành clickable (`onclick="window.location='/Admin/Category/Detail/@item.Id'"`).
- Đặt nút `Xóa Danh mục` lên thanh top của `Areas/Admin/Views/Category/Detail.cshtml`.

## 2026-12-10 — Chuyển Danh mục chính sang dạng Card Grid clickable toàn thẻ

- Chuyển Tab Danh mục chính trong `Areas/Admin/Views/Category/Index.cshtml` từ bảng sang Card Grid 3 cột (`<a href="/Admin/Category/Detail/@item.Id">`), click vào bất kỳ vị trí nào trên card đều vào trang chi tiết.


## 2026-12-10 — Thu gọn Admin Sidebar thành 4 nhóm Dropdown (Accordion)

- Yêu cầu: Gom 4 nhóm menu trên sidebar Admin (`Tổng quan`, `Kiểm duyệt sàn`, `Điều phối & Gói dịch vụ`, `Hệ thống`) thành dropdown để giao diện gọn hơn.
- Đã làm: Cập nhật `RMS.Web/Views/Shared/_PortalLayout.cshtml` dùng Alpine.js (`x-data`, `@@click`, `x-show`, `x-transition`) và icon `chevron-down` xoay theo trạng thái mở/đóng; nhóm chứa route hiện tại tự động mở mặc định.
- Kiểm tra: Dừng daemon cũ `RMS.Web`, chạy `dotnet build RMS.Web\RMS.Web.csproj --no-restore` và khởi động lại daemon `RMS.Web`.

## 2026-12-10 — Giải đáp thuật ngữ UX/UI cho thao tác bỏ cột Thao tác & Click vào Card

- Yêu cầu: Giải thích tên gọi của kỹ thuật xóa cột thao tác ở danh sách, click toàn bộ thẻ để vào trang chi tiết và đặt các thao tác trong trang chi tiết.
- Đã làm: Giải thích các khái niệm **Master-Detail (List-Detail) Pattern**, **Progressive Disclosure** và kỹ thuật **Clickable Card / Whole-Card Link** (áp dụng Fitts's Law); không sửa code.

## 2026-12-10 — Áp dụng Master–Detail & Clickable Card/Row cho toàn bộ 3 Area (Admin, Employer, Candidate)

- Yêu cầu: Xóa cột/nút thao tác trên các trang danh sách, chuyển toàn bộ thao tác vào trang/modal chi tiết và bấm trực tiếp vào thẻ/dòng để mở chi tiết trên cả 3 Area.
- Đã làm:
  - **Admin:** `UserManage/Index.cshtml`, `EmployerRequest/Index.cshtml` (+ `AdminEmployerModals`), `JobReport/Index.cshtml` (+ `AdminJobReportModals`), `JobApprovalController.Detail` + `JobApproval/Index.cshtml` + `Detail.cshtml`, `Curation/Index.cshtml` + `CreateJob.cshtml` + `CreateCompany.cshtml`, `SubscriptionPlan/Index.cshtml`, `CompanySubscription/Index.cshtml`.
  - **Employer:** `JobController.Detail` + `Job/Index.cshtml` + `Detail.cshtml`, `Job/Candidates.cshtml`, `Application/Index.cshtml`, `Followers/Index.cshtml`, `Member/Index.cshtml`.
  - **Candidate:** `Dashboard/AppliedJobs.cshtml`, `Dashboard/SavedJobs.cshtml`, `Dashboard/FollowedCompanies.cshtml`, `Resume/Index.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi động lại daemon `RMS.Web`.

## 2026-12-10 — Tách trang Thống kê Admin thành 4 trang chuyên biệt & bổ sung thống kê Sub-categories

- Yêu cầu: Chia trang thống kê Admin thành từng nghiệp vụ riêng dưới nhóm **Tổng quan** và cập nhật thống kê Categories để phản ánh dữ liệu Sub-categories mới thêm.
- Đã làm:
  - Mở rộng `AdminAnalyticsDTOs` (`AllCategories`, `TopSubCategories`, `SubCategorySupplyDemandDto`) & `AdminAnalyticsService` (thống kê từ `SubCategories`, `JobSubCategories`, `DesiredSubCategoryId`).
  - Tách `DashboardController` + Views thành 4 trang: `Index` (`Thống kê chung`), `RecruitmentFunnel` (`Phễu Ứng tuyển`), `CategoryAnalytics` (`Ngành nghề & Sub-categories` với 2 biểu đồ & 2 bảng chi tiết clickable), `MarketInsights` (`Thị trường, Kỹ năng & Lương`); cập nhật `ExportCsv`.
  - Cập nhật 4 link nhóm `Tổng quan` trong `RMS.Web/Views/Shared/_PortalLayout.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Xếp 2 biểu đồ Ngành nghề & Sub-categories thành 2 section trên dưới

- Yêu cầu: Chia 2 section biểu đồ ở trang `CategoryAnalytics` thành 2 hàng trên dưới để biểu đồ có nhiều không gian hơn.
- Đã làm: Đổi layout `grid-cols-1 lg:grid-cols-2` thành `space-y-6` và tăng chiều cao canvas lên `h-80` trong `RMS.Web/Areas/Admin/Views/Dashboard/CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Gộp bảng Category & Sub-category thành Dropdown Accordion + Search + Phân trang

- Yêu cầu: Gộp 2 bảng ở `/Admin/Dashboard/CategoryAnalytics` thành 1 list danh mục chính có nút mũi tên xổ dropdown Sub-categories bên trong, kèm form search và phân trang.
- Đã làm: Cập nhật `DashboardController.CategoryAnalytics` (lọc theo tên Category/Sub-category và phân trang 6 danh mục/trang) và gộp thành 1 bảng có nút mũi tên xổ danh sách Sub-categories + form tìm kiếm + `<vc:pagination />` trong `CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Chỉnh hướng mũi tên dropdown & chuyển Sub-categories thành dạng danh sách

- Yêu cầu: Mũi tên đóng chỉ ngang, mở chỉ xuống; bên trong Sub-categories hiển thị dạng danh sách.
- Đã làm: Dùng `chevron-right` xoay `rotate-90` khi mở và chuyển danh sách Sub-categories sang dạng list dọc trong `RMS.Web/Areas/Admin/Views/Dashboard/CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Bổ sung bộ khởi tạo dữ liệu test phân bổ đều 30 ngày (`EnsureRichTestDataSeed`)

- Yêu cầu: Tạo bộ khởi tạo dữ liệu tuyển dụng (kèm Sub-categories), ứng viên apply, và NTD phản hồi ảo phân bổ đều theo thời gian để test toàn bộ hệ thống & biểu đồ thống kê.
- Đã làm: Thêm `EnsureRichTestDataSeed(context)` vào `RMS.Web/DbSeeder.cs` (idempotent qua sentinel `seed.cand01@nexustalent.local`):
  - Gắn Sub-categories cho các Job cũ còn thiếu.
  - Seed 28 Ứng viên (`Candidate`, `CandidateCv`, `CandidateCareerExpectation` kèm `DesiredSubCategoryId`, `CandidateSkill`) phân bổ đều 30 ngày.
  - Seed 45 Tin tuyển dụng phủ 12 Categories & Sub-categories phân bổ đều 30 ngày.
  - Seed 160 Đơn ứng tuyển & `ApplicationHistories` (`PENDING`, `VIEWED`, `INTERVIEW`, `REJECTED`) với thời gian nộp và phản hồi NTD phân bổ đều 30 ngày.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web` để thực thi seed.

## 2026-12-10 — Thêm bộ chọn Checkbox so sánh trực quan cho 2 biểu đồ Ngành nghề & Sub-categories

- Yêu cầu: Cho phép người dùng tick chọn các Danh mục / Sub-categories để so sánh trực quan trên 2 biểu đồ ngoài chế độ mặc định Top 8 / Top 10.
- Đã làm: Bổ sung Alpine.js checkbox picker (`Chọn danh mục so sánh`, `Chọn chuyên môn so sánh` kèm ô lọc nhanh, nút `Mặc định`, `Chọn tất cả`, `Bỏ chọn`) và đồng bộ cập nhật real-time lên Chart.js trong `RMS.Web/Areas/Admin/Views/Dashboard/CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Bỏ section Subscription KPI khỏi `/Admin/Dashboard`

- Yêu cầu: Xóa section 4 thẻ Subscription/Boost trên trang `/Admin/Dashboard`.
- Đã làm: Xóa khối `@if (ViewBag.SubscriptionSummary is ...)` trong `RMS.Web/Areas/Admin/Views/Dashboard/Index.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Commit & Push code lên `origin/main`

- Yêu cầu: Push toàn bộ code đã hoàn thiện lên remote repository.
- Đã làm: Stage toàn bộ thay đổi (loại trừ `RMS.Web/appsettings.json` chứa cấu hình local/keys), tạo commit trên nhánh `main` và `git push origin main`.

## 2026-12-10 — Giải đáp về file `RMS.Web/appsettings.json` khi push Git

- Yêu cầu: Xác nhận `appsettings.json` có được push lên hay không.
- Đã làm: Giải thích rõ `RMS.Web/appsettings.json` **chưa được push** (được giữ lại ở local vì chứa khóa/thông tin cấu hình nhạy cảm, tránh bị GitHub Secret Scanning chặn hoặc lộ key).

## 2026-12-10 — Soạn Plan Quản lý Nhân sự NexusTalent, Phân quyền (PBAC), Ủy quyền & Staff Sandbox

- Yêu cầu: Thiết kế plan chi tiết cho quản lý nhân sự nội bộ NexusTalent (mời qua email, chặn trùng email NTD/Ứng viên, cơ chế Staff Sandbox chuyển đổi Admin/NTD/Ứng viên ở nút góc phải để test, phân quyền theo quyền & nhóm quyền, xin cấp quyền, và ủy quyền).
- Đã làm: Khảo sát 10 Admin controllers và `_Layout.cshtml` / `_PortalLayout.cshtml`; lập plan đầy đủ tại `Docs/Admin_Staff_RBAC_And_Delegation_Plan.md` gồm Schema 8 bảng + 2 cột `Users`, Catalog 22 quyền, quy tắc chống leo thang đặc quyền & thu hồi dây chuyền, luồng Sandbox an toàn và lộ trình 5 giai đoạn.

## 2026-12-10 — Giải đáp thời hạn token email mời nhân sự

- Yêu cầu: Hỏi thời gian hết hạn của thư mời nhân sự trong plan.
- Đã làm: Xác nhận trong `Docs/Admin_Staff_RBAC_And_Delegation_Plan.md` đang đặt mặc định **48 giờ** (và hỗ trợ gửi lại mail cấp token mới khi hết hạn); không sửa code.

## 2026-12-10 — Triển khai Quản lý Nhân sự NexusTalent, Phân quyền (PBAC), Xin cấp quyền & Ủy quyền (Phases 1–4)

- Yêu cầu: Triển khai plan `Admin_Staff_RBAC_And_Delegation_Plan.md` (tạm ngưng phần 3 Staff Sandbox, giữ chặt Anti-Re-delegation `CanDelegate = false` khi ủy quyền và Cascading Revocation).
- Đã làm:
  - Core & DAL: Thêm `IsInternalStaff`, `IsSuperAdmin` vào `User.cs` và 9 Entity mới (`InternalStaffProfile`, `InternalStaffInvitation`, `Permission`, `PermissionGroup`, `PermissionGroupItem`, `StaffPermissionGroup`, `StaffDirectPermission`, `PermissionRequest`, `StaffAuditLog`), cập nhật `AppDbContext`, `IUnitOfWork`, `UnitOfWork`.
  - DbSeeder: Thêm `EnsureStaffRbacSchemaAndSeed` tạo 8 bảng + 2 cột `Users`, gán `IsSuperAdmin = 1` cho Admin gốc, seed 22 Permissions & 4 Nhóm quyền mẫu.
  - BLL: Thêm `StaffRbacDtos.cs`, `IPermissionService`/`PermissionService` (tổng hợp quyền hiệu lực, chống ủy quyền bắc cầu, thu hồi dây chuyền, xin cấp quyền), `IStaffService`/`StaffService` (mời qua email 48h, chặn trùng email Employer/Candidate, kích hoạt tài khoản).
  - Web & Security: Thêm `[RequirePermission]`, `AuthController.AcceptStaffInvite`, 5 Admin Controllers (`Staff`, `PermissionGroup`, `PermissionRequest`, `Delegation`, `AccessDenied`) + Views chuẩn Master–Detail, gắn `[RequirePermission]` lên 10 Admin Controllers hiện hữu, và cập nhật Sidebar động theo quyền tại `_PortalLayout.cshtml`.
- Kiểm tra: Build `RMS.Web` và khởi chạy daemon để chạy `DbSeeder`.

## 2026-12-10 — Giải đáp cơ chế gắn `[RequirePermission]` lên Controller/Action

- Yêu cầu: Xác nhận việc kiểm tra quyền có gắn thẳng lên Controller hay không.
- Đã làm: Giải thích rõ `[RequirePermission]` (`IAuthorizationFilter`) gắn trực tiếp trên Controller/Action để chặn truy cập URL/POST trái phép, kết hợp lọc Sidebar động ở `_PortalLayout.cshtml`, đồng thời lưu ý khả năng gắn chi tiết thêm lên các Action POST (`*.APPROVE`, `*.MANAGE`, `*.MODERATE`) nếu muốn tách riêng quyền chỉ xem và quyền thao tác.

## 2026-12-10 — Tư vấn kiến trúc `[RequirePermission]` Filter vs Middleware

- Yêu cầu: Đánh giá việc gắn phân quyền trên Controller có ổn không và có cần tách ra Middleware hay không.
- Đã làm: Phân tích ưu/nhược điểm giữa Authorization Filter (`[RequirePermission]`) và Middleware map route, khuyến nghị giữ `[RequirePermission]` theo chuẩn ASP.NET Core MVC và đề xuất 2 nâng cấp thực tế nếu muốn siết chặt hơn (gắn thêm quyền `APPROVE`/`MANAGE`/`MODERATE` lên các action POST và kiểm tra trạng thái `SUSPENDED` real-time).

## 2026-12-10 — Giải thích việc tách quyền Xem (`*.VIEW`) và Thao tác (`*.APPROVE`/`*.MANAGE`)

- Yêu cầu: Giải thích đoạn đề xuất gắn thêm quyền thao tác (`POST`) ở 6 Admin Controllers.
- Đã làm: Giải thích cụ thể bằng ví dụ `EmployerRequestController` (`COMPANY.VIEW` vs `COMPANY.APPROVE`); chưa sửa code, chờ user xác nhận có muốn gắn chi tiết không.

## 2026-12-10 — Gắn phân quyền chi tiết lên các Action thao tác của 6 Admin Controllers

- Yêu cầu: Tách rạch ròi quyền Chỉ xem (`*.VIEW`) và quyền Thao tác trên 6 Admin Controllers.
- Đã làm: Gắn `[RequirePermission("COMPANY.APPROVE")]`, `REPORT.RESOLVE`, `JOB.MODERATE`, `CURATION.MANAGE`, `SUBSCRIPTION.MANAGE`, `USER.MANAGE` lên các Action `POST`/`Create`/`Edit`/`Delete` trong `EmployerRequestController`, `JobReportController`, `JobApprovalController`, `CurationController`, `CompanySubscriptionController`, `UserManageController`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Tự động tick hiển thị quyền khi chọn Nhóm quyền ở trang Mời nhân viên

- Yêu cầu: Khi click chọn Nhóm quyền ở `/Admin/Staff/Invite`, danh sách quyền bên dưới tự động checked để người dùng biết nhóm đó gồm những quyền nào.
- Đã làm: Truyền `groupPermsMap` sang Alpine.js trong `RMS.Web/Areas/Admin/Views/Staff/Invite.cshtml`; khi tick Nhóm quyền, các quyền thuộc nhóm tự động hiện checked (`disabled` + badge `Từ nhóm đã chọn` để tránh lưu trùng vào quyền lẻ) và tự động bỏ check khi bỏ chọn nhóm.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Trang Detail từ tab Lời mời `/Admin/Staff?tab=invitations`

- Yêu cầu: Bấm vào mục ở `/Admin/Staff?tab=invitations` mở trang chi tiết nhân sự để gắn thêm quyền, block nhân sự, thu hồi quyền.
- Đã làm: Bổ sung `AcceptedUserId` & `InvitationDetailDto` trong `StaffRbacDtos.cs` / `StaffService.cs`, thêm `InvitationDetail` + `UpdateInvitationPermissions` trong `StaffController.cs` và `Areas/Admin/Views/Staff/InvitationDetail.cshtml`; cập nhật `Staff/Index.cshtml` điều hướng sang `Detail/{AcceptedUserId}` (nếu đã kích hoạt) hoặc `InvitationDetail/{Id}` (nếu chưa kích hoạt).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Gộp UI phân quyền Staff/Detail thành checklist 1 nút `Lưu thay đổi`

- Yêu cầu: Đổi phần cấp quyền lẻ ở `/Admin/Staff/Detail/{id}` thành dạng list check và gộp 2 nút lưu nhóm quyền + cấp quyền ngay thành 1 nút `Lưu thay đổi`.
- Đã làm: Thêm `SaveStaffPermissions` trong `IPermissionService`/`PermissionService` và `StaffController.SavePermissions`; cập nhật `Areas/Admin/Views/Staff/Detail.cshtml` gộp chung form Nhóm quyền & Quyền lẻ (auto-check quyền từ nhóm, 1 nút `Lưu thay đổi`).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.


## 2026-12-10 — Lưu artifact Kế hoạch Quản lý Nhân sự, Phân quyền (PBAC) & Ủy quyền

- Yêu cầu: Lưu file kế hoạch *Kế hoạch Triển khai: Quản lý Nhân sự NexusTalent, Phân quyền (PBAC), Ủy quyền & Chế độ Test Đa vai trò*.
- Đã làm: Cập nhật trạng thái lộ trình 5 giai đoạn trong `Docs/Admin_Staff_RBAC_And_Delegation_Plan.md` (Giai đoạn 1–4 `[Đã hoàn thành]`, Giai đoạn 5 Staff Sandbox `[Tạm ngưng theo yêu cầu]`) và lưu bản đầy đủ làm artifact `admin_staff_rbac_and_delegation_plan.md`. Không sửa source code; server `RMS.Web` (`task-6327`) tiếp tục chạy.


## 2026-12-10 — Đề xuất ý tưởng nghiệp vụ Ứng viên Report Doanh nghiệp / Tin tuyển dụng (Lừa đảo, Đa cấp)

- Yêu cầu: Gợi ý ý tưởng thiết kế cho nghiệp vụ ứng viên report doanh nghiệp hoặc tin tuyển dụng lừa đảo, đa cấp.
- Đã làm: Kiểm tra hiện trạng `RMS.Core/Entities/JobReport.cs`, `RMS.Web/Areas/Admin/Controllers/JobReportController.cs` và `RMS.Web/Controllers/JobController.cs` (hiện mới hỗ trợ report từng `Job`, chưa có report `Company`, chưa có upload bằng chứng, chưa có auto-hold/blacklist MST hay cảnh báo ứng viên đã nộp CV); tổng hợp đề xuất 5 nhóm nghiệp vụ để user chọn hướng lập plan. Không sửa code sản phẩm.


## 2026-12-10 — Soạn và lưu Plan Nghiệp vụ Trust & Safety (Chống lừa đảo, đa cấp)

- Yêu cầu: Viết 1 file plan hoàn chỉnh cho nghiệp vụ ứng viên report doanh nghiệp hoặc tin tuyển dụng lừa đảo, đa cấp.
- Đã làm: Kiểm tra `CompanyController.cs`, `Candidate/DashboardController.cs`, `MinioStorageService.cs`; soạn plan đầy đủ 5 phần (hiện trạng, 5 trụ cột nghiệp vụ, schema mở rộng `Job_Reports` + `Report_Evidences` + `Entity_Blacklists`, kiến trúc `TrustSafetyService` + quyền `REPORT.BLACKLIST_COMPANY`, lộ trình 4 giai đoạn) tại `Docs/Trust_And_Safety_Reporting_Plan.md` và lưu artifact `trust_and_safety_reporting_plan.md`. Không sửa code sản phẩm.


## 2026-12-10 — Triển khai Nghiệp vụ Trust & Safety (Chống lừa đảo, Đa cấp & Bảo vệ Ứng viên)

- Yêu cầu: Triển khai plan `Trust_And_Safety_Reporting_Plan.md` kèm các góp ý: lưu bằng chứng MinIO qua biến môi trường, chỉ ứng viên đã apply trong 7 ngày mới được report Tin hoặc Công ty, cố định 9 case báo cáo + thêm Dashboard Báo cáo, thông số Auto-Quarantine động có phân quyền, và cảnh báo khẩn ứng viên đã apply trong 7 ngày.
- Đã làm:
  - Cấu hình & Core/DAL: Thêm `.env` (đưa vào `.gitignore`, load vào biến môi trường trong `Program.cs`, không ghi mật khẩu vào tài liệu/log); cập nhật `JobReport.cs` (hỗ trợ `TargetType`, `CompanyId`, `SuspectContact`, `TrustWeight`, `IsHighRisk`, `MatchedKeywords`, `ReviewedByUserId`, `ActionTaken`), thêm `ReportEvidence.cs`, `EntityBlacklist.cs`, `TrustSafetySetting.cs`, cập nhật `AppDbContext`, `IUnitOfWork`, `UnitOfWork`.
  - DbSeeder: Thêm `EnsureTrustSafetySchemaAndSeed` (DDL idempotent + backfill `CompanyId` + seed `Trust_Safety_Settings`) và bổ sung 3 quyền vào catalog (`ANALYTICS.REPORT`, `REPORT.BLACKLIST_COMPANY`, `REPORT.SETTINGS_MANAGE`).
  - BLL: Tạo `EvidenceMinioStorageService` (bucket cấu hình qua env var) và `TrustSafetyService` (9 case cố định, kiểm tra điều kiện 7 ngày sau apply, chống spam/ngày, chấm điểm `TrustWeight`, quét từ khóa rủi ro, Auto-Quarantine `UNDER_REVIEW`, xử lý 3 cấp độ, cảnh báo khẩn ứng viên trong 7 ngày, thống kê Dashboard, quản lý Blacklist & Settings); tích hợp kiểm tra Blacklist khi đăng ký NTD trong `AuthService.cs`.
  - Web & Views: Tạo `ReportEvidenceController` (stream ảnh bằng chứng qua quyền), `_ReportTargetModal.cshtml` dùng chung ở `/Job/Detail` & `/Company/Detail`, `Candidate/Dashboard/MyReports`, nâng cấp `Admin/JobReport` (Master–Detail gom nhóm `Index` + `TargetDetail` + `Settings`), thêm `Admin/Blacklist`, `Admin/Dashboard/ReportAnalytics` (Chart.js) và cập nhật menu `_PortalLayout.cshtml`.
- Kiểm tra: `dotnet build RMS.Web\RMS.Web.csproj --no-restore` đạt 0 Error(s); khởi chạy `RMS.Web` (`task-6541`) trên `https://localhost:50992` / `http://localhost:50993`, `DbSeeder` chạy thành công.


## 2026-12-10 — Thay thế `<select>` thuần bằng `<vc:dropdown>` trên các view Trust & Safety

- Yêu cầu: Sửa dropdown bị sai (đang dùng `<select>` thuần) trên trang `/Admin/JobReport`.
- Đã làm: Chuyển sang dùng ViewComponent `<vc:dropdown>` (`DropdownViewModel`) trong `Areas/Admin/Views/JobReport/Index.cshtml`, `Areas/Admin/Views/Blacklist/Index.cshtml` và `Views/Shared/_ReportTargetModal.cshtml`.
- Kiểm tra: Dừng daemon cũ, build lại `RMS.Web` và khởi chạy lại server.


## 2026-12-10 — Bổ sung bộ Seeder dữ liệu mẫu Trust & Safety (Báo cáo, Bằng chứng, Blacklist, Đơn ứng tuyển 7 ngày)

- Yêu cầu: Tạo dữ liệu ảo seeder xuống DB để test hệ thống, đặc biệt có dữ liệu tuyển dụng và báo cáo để test chức năng Report mới.
- Đã làm: Thêm `EnsureTrustSafetySampleDataSeed` (idempotent theo MST `0399887766`) trong `RMS.Web/DbSeeder.cs`: tạo 2 doanh nghiệp mẫu (`APPROVED` và `UNDER_REVIEW`), 3 tin tuyển dụng mẫu, đơn `Applications` trong 2–3 ngày gần nhất cho `candidate@test.com` (đạt điều kiện 7 ngày để test gửi report ngay), 14 bản ghi `Job_Reports` trải đều 14 ngày phủ đủ 9 lý do cố định, 2 ảnh bằng chứng PNG mẫu tại `wwwroot/uploads/evidences/` gắn `Report_Evidences`, và 3 mục `Entity_Blacklists` mẫu.
- Kiểm tra: Build `RMS.Web` và khởi chạy server để chạy `DbSeeder`.


## 2026-12-10 — Mở rộng Sub-categories full-width & tách riêng cột Requirements trên form Tạo/Sửa tin tuyển dụng

- Yêu cầu: Ở trang create tin tuyển dụng, đưa phần Ngành nghề & Chuyên môn con thành full-width, đẩy Địa điểm làm việc xuống dưới, và tách riêng Mô tả công việc với Yêu cầu ứng viên thành 2 trường độc lập cả dưới DB lẫn UI.
- Đã làm: Thêm `Requirements` vào `Job.cs`, DDL idempotent `ALTER TABLE dbo.Jobs ADD Requirements NVARCHAR(MAX) NULL` trong `DbSeeder.cs`, `JobDTO.cs`, `JobService.cs`, `EmployerJobFormViewComponent.cs`, `Employer/JobController.cs`, `Employer/Views/Job/Edit.cshtml`; cập nhật `Views/Shared/Components/EmployerJobForm/Default.cshtml` (Sub-categories full-width 3 cột, Địa điểm làm việc xuống hàng dưới, 2 textarea riêng `JobDescription` & `Requirements`) và hiển thị `Requirements` tại `Views/Job/Detail.cshtml` & `Areas/Employer/Views/Job/Detail.cshtml`.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server để chạy DDL `DbSeeder`.


## 2026-12-10 — Seed dữ liệu ứng tuyển ảo cho Tổng Công ty Thương mại và Xuất nhập khẩu Viettel

- Yêu cầu: Tạo dữ liệu ứng tuyển ảo cho `CÔNG TY TNHH MỘT THÀNH VIÊN TỔNG CÔNG TY THƯƠNG MẠI VÀ XUẤT NHẬP KHẨU VIETTEL`.
- Đã làm: Thêm `EnsureViettelMockApplicationsSeed` vào `RMS.Web/DbSeeder.cs` tạo đơn `Applications` trong 1–6 ngày gần nhất cho tối đa 4 tin của Viettel từ các ứng viên mẫu (gồm cả `candidate@test.com` để đủ điều kiện 7 ngày test Report).
- Kiểm tra: Build `RMS.Web` và khởi chạy server để chạy `DbSeeder`.


## 2026-12-11 — Commit & Push code lên repository

- Yêu cầu: Push code lên remote repository.
- Đã làm: Kiểm tra `git status -s` (xác nhận `.env` đã được `.gitignore` loại trừ), stage toàn bộ thay đổi, tạo commit và push lên branch hiện tại.


## 2026-12-11 — Khởi chạy lại dự án RMS.Web

- Yêu cầu: Khởi chạy lại dự án sau khi background tasks dừng do server restart.
- Đã làm: Khởi chạy lại `dotnet run --project RMS.Web\RMS.Web.csproj --no-build` và xác nhận server lắng nghe tại `https://localhost:50992` / `http://localhost:50993`.


## 2026-12-11 — Thiết kế lại Card Tin tuyển dụng (JobCard) theo mẫu mới

- Yêu cầu: Sửa lại giao diện card tin tuyển dụng bên phía website theo ảnh mẫu (badge sao cam góc logo, pill `HOT` phía trên tiêu đề, 2 pill xám lương/địa điểm, nút tim viền xanh tròn).
- Đã làm: Cập nhật `RMS.Web/Views/Shared/Components/JobCard/Default.cshtml` (variant `compact`).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Tách màu 2 pill Mức lương & Địa điểm trên JobCard

- Yêu cầu: Làm 2 pill mức lương và địa điểm trên card tin tuyển dụng khác màu nhau để tăng độ nhận diện.
- Đã làm: Cập nhật `RMS.Web/Views/Shared/Components/JobCard/Default.cshtml` (pill Lương dùng `bg-emerald-50 text-[#009643] font-bold`, pill Địa điểm dùng `bg-slate-100 text-slate-700`).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Sửa lỗi xếp hạng & hết hạn sớm `00:00:00` ở Đề xuất Tin (Curation)

- Yêu cầu: Sửa lỗi section Việc làm tốt nhất đưa tin mới lên đầu trong khi tin được đề xuất ưu tiên bị đẩy xuống dưới.
- Phát hiện: 3 bản ghi `JobPlacements` (`Id` 1, 2, 3) có `EndAt = 2026-12-11 00:00:00` do date picker chỉ gửi phần ngày, nên qua nửa đêm `SubscriptionMaintenanceHostedService` tự động tắt `IsActive = 0`.
- Đã làm: Thêm `NormalizeEndAt` trong `RMS.BLL/Services/CurationService.cs` để chuẩn hóa `EndAt` không có giờ thành `23:59:59`; cập nhật sắp xếp ưu tiên item có placement lên trước trong `RMS.Web/Controllers/HomeController.cs`; khôi phục `IsActive = 1, EndAt = 2026-12-11 23:59:59` cho 3 bản ghi bị ảnh hưởng trong DB.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Giải đáp vị trí kết nối Database của dự án

- Yêu cầu: Hỏi phần kết nối DB của dự án nằm ở đâu.
- Đã làm: Kiểm tra và chỉ rõ 3 vị trí (`RMS.Web/appsettings.json`, `RMS.Web/Program.cs`, `RMS.DAL/AppDbContext.cs`), không sao chép thông tin xác thực vào log/tài liệu.


## 2026-12-11 — Tự động gỡ nhãn trên card khi hết thời gian đề xuất

- Yêu cầu: Các tin tuyển dụng khi hết thời gian đề xuất phải tự động bị gỡ nhãn trên card.
- Phát hiện: `HomeController.cs` và `JobController.cs` đang gán sẵn `IsHot = SalaryMax >= 40000000m`, khiến tin hết hạn đề xuất (hoặc chưa từng đề xuất) vẫn hiện nhãn `HOT` và huy hiệu sao cam nếu lương >= 40 triệu.
- Đã làm: Bỏ điều kiện tự gắn `IsHot` theo lương trong `HomeController.cs` và `JobController.cs`; `IsHot` và `BadgeText`/`BadgeColor` chỉ được lấy từ `bestPlacements`/`attrPlacements` còn hiệu lực.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Nâng cấp bộ lọc chuyên nghiệp cho trang Tìm kiếm Việc làm (`/Job`)

- Yêu cầu: Làm lại bộ lọc ở trang `/Job` chuyên nghiệp hơn và gắn thêm Categories & Sub-categories vào.
- Đã làm: Mở rộng `JobFilterDto` (`SubCategoryIds`, `SortBy`) và `JobService.SearchPublicJobsAsync` (lọc đa chuyên môn, mức lương tối thiểu `SalaryMin`, sắp xếp `priority`/`newest`/`salary_desc`); cập nhật `JobController.Index`; thiết kế lại `Views/Job/Index.cshtml` với cây Accordion Ngành nghề & Chuyên môn con có ô tìm nhanh, `<vc:dropdown>` Địa điểm & Cấp bậc, pill chọn Mức lương & Hình thức, dải chip bộ lọc đang áp dụng và card clickable.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Mở rộng kích thước sidebar bộ lọc trang `/Job`

- Yêu cầu: Làm sidebar bộ lọc trên trang `/Job` bự hơn để các thành phần bên trong có nhiều không gian hơn.
- Đã làm: Mở rộng container từ `max-w-7xl` lên `max-w-[1440px]` và tăng bề rộng sidebar từ `310px` lên `lg:w-[380px] xl:w-[400px]` trong `RMS.Web/Views/Job/Index.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Thiết lập Docker & Docker Compose cho dự án

- Yêu cầu: Set up Docker Compose cho dự án.
- Đã làm: Tạo `.dockerignore`, `Dockerfile` (multi-stage .NET 8 SDK -> ASP.NET 8 runtime), `docker-compose.yml` (`sqlserver` + healthcheck, `rms-web` mount `wwwroot/uploads` & nạp `.env`, và `minio` dưới profile `local-storage`), cùng `.env.example` (không chứa thông tin xác thực thật).
- Kiểm tra: `docker compose config --quiet` và `docker compose --profile local-storage config --quiet` đều hợp lệ (exit 0). Chưa chạy `docker compose up --build`.


## 2026-12-11 — Tạo tài liệu hướng dẫn khởi chạy Docker Compose

- Yêu cầu: Viết thêm file Markdown hướng dẫn khởi chạy các compose.
- Đã làm: Tạo `Docs/DOCKER_COMPOSE_GUIDE.md` hướng dẫn cấu hình `.env`, 3 kịch bản chạy (`docker compose up -d --build`, `--profile local-storage`, rebuild riêng `rms-web`), bảng lệnh quản trị và xử lý sự cố (không ghi mật khẩu thật).


## 2026-12-11 — Commit & Push toàn bộ mã nguồn và cấu hình Docker Compose

- Yêu cầu: Push code lên remote repository.
- Đã làm: Cho phép theo dõi `.env.example` trong `.gitignore` (giữ `.env` ngoài Git), stage toàn bộ thay đổi, commit và push lên remote.
