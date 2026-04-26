# InteractHub API Specification

Tai lieu nay mo ta chi tiet API theo module, bao gom endpoint, request/response va dac ta loi.

## 1. Tong quan

- Nen tang: `.NET 8`, `ASP.NET Core Web API`, `Entity Framework Core`, `ASP.NET Core Identity`, `SignalR`
- Base URL (local): `https://<host>:<port>/`
- Swagger chi bat trong moi truong Development.
- Kieu route:
  - Da so endpoint dung dang: `api/[controller]/[action]`
  - Notification dung dang: `api/Notification/...`

## 2. Xac thuc va phien dang nhap

He thong dung `AddIdentityApiEndpoints<ApplicationUser>()` + `MapIdentityApi<ApplicationUser>()`, vi vay co nhom endpoint Identity mac dinh de dang ky/dang nhap/quan ly tai khoan.

### 2.1 Identity API mac dinh (Auth)

Thong thuong bao gom cac endpoint duoi day (tuy version .NET co the co khac biet nho):

- `POST /register`
- `POST /login`
- `POST /refresh`
- `POST /confirmEmail`
- `POST /resendConfirmationEmail`
- `POST /forgotPassword`
- `POST /resetPassword`
- `GET /manage/info`
- `POST /manage/info`
- `POST /manage/2fa`

Cookie auth duoc cau hinh:
- `HttpOnly = true`
- `SameSite = Lax`
- `SecurePolicy = SameAsRequest`

### 2.2 AuthController

- `POST /api/Auth/Logout`
  - Yeu cau: da dang nhap (`[Authorize]`)
  - Request body: khong co
  - Response `200`:
    ```json
    { "message": "Dang xuat thanh cong." }
    ```

## 3. Quy uoc du lieu va loi

### 3.1 Quy uoc response

Project khong dung 1 envelope chung cho tat ca endpoint. Moi endpoint tra ve:
- Object response typed (vd `GetPostsRes`, `GetProfileRes`)
- Hoac object don gian co `message`
- Hoac `404` khong body (mot so endpoint Post)

### 3.2 Quy uoc loi chung

- `400 BadRequest`:
  - Du lieu vao khong hop le
  - Vi pham rule nghiep vu (vd tu ket ban voi chinh minh, trung request, noi dung rong)
- `401 Unauthorized`:
  - Chua xac thuc hoac token/cookie khong hop le
- `403 Forbidden`:
  - Da xac thuc nhung khong co quyen thao tac tai nguyen (vd sua/xoa bai cua nguoi khac)
- `404 NotFound`:
  - Tai nguyen khong ton tai hoac khong thuoc nguoi dung hien tai
- `500 Internal Server Error`:
  - Loi khong duoc bat tuong minh trong controller/service

> Luu y: nhieu endpoint bat exception va tra ve body dang:
> `{"message":"..."}`.

### 3.3 Enum gia tri quan trong

- `FriendRequestStatus`
  - `1 = Pending`
  - `2 = Accepted`
  - `3 = Rejected`
  - `4 = Cancelled`
- `NotificationType`
  - `1 = FriendRequest`
  - `2 = AcceptFriend`
  - `3 = Follow`
  - `4 = Like`
  - `5 = Comment`
  - `99 = System`
- `UserStatus`
  - `1 = Active`
  - `2 = InActive`

---

## 4. Module User

Tat ca endpoint trong module nay yeu cau dang nhap.

### 4.1 Lay danh sach user active

- `GET /api/User/GetAllActiveUsers`
- Auth: bat buoc
- Query: khong co
- Response `200` (`GetAllActiveUsersRes`):
  - `data: UserDTO[]`
  - `UserDTO`:
    - `id: guid`
    - `firstName: string`
    - `lastName: string`
    - `emailId: string`
    - `status: number`
    - `statusText: string`

Loi:
- `401` neu chua dang nhap
- `500` neu loi he thong

---

## 5. Module Profile

Tat ca endpoint deu co `[Authorize]`.

### 5.1 Lay profile cua chinh minh

- `GET /api/Profile/GetMyProfile`
- Response `200` (`GetProfileRes`):
  - `data: ProfileDTO`

### 5.2 Lay profile theo userId

- `GET /api/Profile/GetByUserId/{userId}`
- Path param:
  - `userId: guid`
- Response:
  - `200` (`GetProfileRes`)
  - `404`:
    ```json
    { "message": "Khong tim thay nguoi dung." }
    ```

### 5.3 Cap nhat profile cua chinh minh

- `PUT /api/Profile/UpdateMyProfile`
- Request body (`UpdateMyProfileReq`):
  - `firstName: string` (bat buoc, khong rong sau trim)
  - `lastName: string` (bat buoc, khong rong sau trim)
  - `phoneNumber?: string`
  - `avatarUrl?: string`
  - `bio?: string`
  - `dateOfBirth?: datetime`
  - `gender?: string`
  - `address?: string`
- Response `200` (`UpdateMyProfileRes`):
  - `message: "Cap nhat thong tin ca nhan thanh cong."`
  - `data: ProfileDTO`
- Loi:
  - `400` neu firstName/lastName rong, hoac loi update Identity
  - `404` neu khong tim thay user

### 5.4 Doi mat khau

- `POST /api/Profile/ChangePassword`
- Request body (`ChangePasswordReq`):
  - `currentPassword: string`
  - `newPassword: string`
- Response `200`:
  ```json
  { "message": "Doi mat khau thanh cong." }
  ```
- Loi:
  - `400` neu password rong hoac vi pham policy Identity
  - `404` neu user khong ton tai

### 5.5 ProfileDTO

- `userId: guid`
- `firstName: string`
- `lastName: string`
- `fullName: string`
- `email: string`
- `phoneNumber?: string`
- `avatarUrl?: string`
- `bio?: string`
- `dateOfBirth?: datetime`
- `gender?: string`
- `address?: string`
- `joinedOn: datetimeoffset`
- `stats: ProfileStatsDTO`
  - `postCount: number`
  - `friendCount: number`
  - `followerCount: number`
  - `followingCount: number`

---

## 6. Module Post

Tat ca endpoint deu co `[Authorize]`.

### 6.1 Lay bang tin (feed)

- `GET /api/Post/GetFeed?pageNumber=1&pageSize=20`
- Query:
  - `pageNumber` mac dinh `1`, neu <= 0 se ve `1`
  - `pageSize` mac dinh `20`, toi da `100`
- Response `200` (`GetPostsRes`):
  - `data: PostDTO[]`
  - `totalCount: number`
  - `pageNumber: number`
  - `pageSize: number`

### 6.2 Lay bai viet cua minh

- `GET /api/Post/GetMyPosts?pageNumber=1&pageSize=20`
- Response giong `GetFeed`.

### 6.3 Lay chi tiet bai viet

- `GET /api/Post/GetById/{postId}`
- Response:
  - `200` (`GetPostByIdRes`)
  - `404` (khong body) neu khong tim thay post

### 6.4 Tao bai viet

- `POST /api/Post/Create`
- Request (`CreatePostReq`):
  - `content: string` (bat buoc, khong rong sau trim)
  - `imageUrl?: string` (neu rong -> null)
- Response `200` (`UpsertPostRes`):
  - `message: "Tao bai dang thanh cong."`
  - `data: PostDTO`
- Loi:
  - `400` neu `content` rong

### 6.5 Cap nhat bai viet

- `PUT /api/Post/Update/{postId}`
- Request (`UpdatePostReq`):
  - `content: string` (bat buoc)
  - `imageUrl?: string`
- Response:
  - `200` (`UpsertPostRes`)
  - `404` (khong body) neu post khong ton tai
  - `403` voi body `{ "message": "Ban khong co quyen sua bai dang nay." }`
  - `400` neu du lieu khong hop le

### 6.6 Xoa bai viet

- `DELETE /api/Post/Delete/{postId}`
- Response:
  - `200`:
    ```json
    { "message": "Xoa bai dang thanh cong." }
    ```
  - `404` (khong body) neu post khong ton tai
  - `403` neu khong co quyen xoa

### 6.7 Like/Unlike bai viet

- `POST /api/Post/ToggleLike/{postId}`
- Co che toggle:
  - Chua like -> them like
  - Da like -> bo like
- Response `200` (`ToggleLikePostRes`):
  - `postId: guid`
  - `isLiked: boolean`
  - `likeCount: number`
- Loi:
  - `404` (khong body) neu post khong ton tai

### 6.8 PostDTO

- `id: guid`
- `userId: guid`
- `authorName: string`
- `content: string`
- `imageUrl?: string`
- `likeCount: number`
- `commentCount: number`
- `isLikedByCurrentUser: boolean`
- `createdOn: datetimeoffset`

---

## 7. Module Friend (Ket ban & Theo doi)

Tat ca endpoint deu co `[Authorize]`.

### 7.1 Gui loi moi ket ban

- `POST /api/Friend/SendRequest`
- Request (`SendFriendRequestReq`):
  - `targetUserId: guid`
- Response `200` (`SendFriendRequestRes`)
  - `message: "Gui loi moi ket ban thanh cong."`
  - `data: FriendRequestDTO`
- Loi:
  - `400` khi:
    - `targetUserId` rong
    - thao tac voi chinh minh
    - da la ban
    - da ton tai request pending
    - vuot gioi han toi da `5000` ban
  - `404` neu target user khong ton tai

### 7.2 Chap nhan loi moi

- `POST /api/Friend/AcceptRequest/{requestId}`
- Response:
  - `200`:
    ```json
    { "message": "Chap nhan loi moi ket ban thanh cong." }
    ```
  - `404`:
    ```json
    { "message": "Khong tim thay yeu cau ket ban hop le." }
    ```
  - `400` neu vuong business rule khi add friend

### 7.3 Tu choi loi moi

- `POST /api/Friend/RejectRequest/{requestId}`
- Response:
  - `200`:
    ```json
    { "message": "Da tu choi loi moi ket ban." }
    ```
  - `404` neu request khong hop le

### 7.4 Huy loi moi da gui

- `POST /api/Friend/CancelRequest/{requestId}`
- Response:
  - `200`:
    ```json
    { "message": "Huy loi moi ket ban thanh cong." }
    ```
  - `404` neu khong tim thay request pending de huy

### 7.5 Danh sach request ket ban

- `GET /api/Friend/GetPendingReceivedRequests`
- `GET /api/Friend/GetPendingSentRequests`
- Response `200` (`GetFriendRequestsRes`):
  - `data: FriendRequestDTO[]`

### 7.6 Danh sach ban be

- `GET /api/Friend/GetFriends`
- Response `200` (`GetFriendsRes`)
  - `data: FriendUserDTO[]`

### 7.7 Xoa ban

- `DELETE /api/Friend/RemoveFriend/{targetUserId}`
- Response:
  - `200`:
    ```json
    { "message": "Xoa ban be thanh cong." }
    ```
  - `404`:
    ```json
    { "message": "Khong tim thay quan he ban be de xoa." }
    ```
  - `400` neu request khong hop le

### 7.8 Follow / Unfollow

- `POST /api/Friend/Follow`
  - Request (`FollowUserReq`): `targetUserId`
  - Response:
    - `200`: `{ "message": "Theo doi thanh cong." }`
    - `400`: `{ "message": "Ban da theo doi nguoi dung nay roi." }` hoac loi business
    - `404`: neu target user khong ton tai

- `POST /api/Friend/Unfollow`
  - Request (`FollowUserReq`): `targetUserId`
  - Response:
    - `200`: `{ "message": "Huy theo doi thanh cong." }`
    - `404`: `{ "message": "Ban chua theo doi nguoi dung nay." }`
    - `400`: neu request khong hop le

### 7.9 Danh sach follower/following

- `GET /api/Friend/GetFollowers`
- `GET /api/Friend/GetFollowing`
- Response `200` (`GetFollowUsersRes`)
  - `data: FollowUserDTO[]`

### 7.10 Trang thai quan he voi 1 user

- `GET /api/Friend/GetRelationshipStatus/{targetUserId}`
- Response `200` (`GetFriendRelationshipStatusRes`)
  - `data`:
    - `targetUserId`
    - `isFriend`
    - `hasPendingRequestFromCurrentUser`
    - `hasPendingRequestToCurrentUser`
    - `isFollowing`
    - `isFollowedByTargetUser`
- Loi:
  - `400` neu target invalid/tu thao tac voi chinh minh
  - `404` neu target user khong ton tai

### 7.11 DTO trong module Friend

- `FriendRequestDTO`:
  - `id`, `requesterId`, `requesterName`, `requesterEmail`
  - `addresseeId`, `addresseeName`, `addresseeEmail`
  - `status`, `statusText`, `createdOn`, `respondedOn?`
- `FriendUserDTO`:
  - `userId`, `fullName`, `email`, `since`
- `FollowUserDTO`:
  - `userId`, `fullName`, `email`, `followedOn`

---

## 8. Module Notification

Tat ca endpoint deu co `[Authorize]`.
Controller nay dung route goc: `api/Notification`.

### 8.1 Lay danh sach thong bao

- `GET /api/Notification?pageNumber=1&pageSize=20`
- Query:
  - `pageNumber` <= 0 se thanh `1`
  - `pageSize` <= 0 se thanh `20`, toi da `100`
- Response `200` (`GetNotificationsRes`):
  - `data: NotificationDTO[]`
  - `totalCount: number`
  - `pageNumber: number`
  - `pageSize: number`

### 8.2 Dem thong bao chua doc

- `GET /api/Notification/UnreadCount`
- Response `200` (`GetUnreadNotificationCountRes`):
  - `count: number`

### 8.3 Danh dau da doc 1 thong bao

- `PUT /api/Notification/MarkAsRead/{id}`
- Response:
  - `200`:
    ```json
    { "message": "Danh dau da doc thanh cong." }
    ```
  - `404`:
    ```json
    { "message": "Khong tim thay thong bao." }
    ```

### 8.4 Danh dau da doc tat ca

- `PUT /api/Notification/MarkAllAsRead`
- Response `200`:
  - `message: "Danh dau tat ca da doc thanh cong."`
  - `affectedCount: number`

### 8.5 NotificationDTO

- `id: guid`
- `recipientId: guid`
- `senderId?: guid`
- `senderName: string`
- `message: string`
- `type: NotificationType`
- `typeText: string`
- `isRead: boolean`
- `url?: string`
- `createdOn: datetimeoffset`

---

## 9. Realtime Notification (SignalR)

- Hub endpoint: `GET/WS /hubs/notifications`
- Co che gui event tu server:
  - Event name: `notification_received`
  - Payload: `NotificationDTO`
- Khi cac hanh dong sau xay ra, he thong co the tao notification:
  - Gui loi moi ket ban
  - Chap nhan ket ban
  - Follow user
  - Like bai viet

---

## 10. Module Report (Bao cao bai viet)

Tat ca endpoint deu co `[Authorize]`.

### 10.1 Tao report bai viet

- `POST /api/Report/CreatePostReport`
- Request (`CreatePostReportReq`):
  - `postId: guid` (bat buoc)
  - `reason: string` (bat buoc, khong rong sau trim)
  - `description?: string`
- Response `200` (`CreatePostReportRes`):
  - `message: "Report bai viet thanh cong."`
  - `data: PostReportDTO`
- Loi:
  - `400` neu request khong hop le, report trung pending, hoac tu report bai viet cua minh
  - `404` neu khong tim thay bai viet

### 10.2 Lay report cua chinh minh

- `GET /api/Report/GetMyReports`
- Response `200` (`GetPostReportsRes`):
  - `data: PostReportDTO[]`

### 10.3 Lay danh sach report dang cho xu ly

- `GET /api/Report/GetPendingReports`
- Response `200` (`GetPostReportsRes`):
  - `data: PostReportDTO[]`

### 10.4 Xu ly report

- `PUT /api/Report/Process/{reportId}`
- Request (`ProcessPostReportReq`):
  - `shouldTakeAction: boolean`
    - `true`: he thong mark report `Reviewed` va xoa mem bai viet bi report
    - `false`: he thong mark report `Rejected`
  - `resolutionNote?: string`
- Response `200` (`ProcessPostReportRes`):
  - `message: "Xu ly report thanh cong."`
  - `data: PostReportDTO`
- Loi:
  - `400` neu report da duoc xu ly truoc do
  - `404` neu khong tim thay report

### 10.5 PostReportDTO

- `id: guid`
- `postId: guid`
- `reporterId: guid`
- `reporterName: string`
- `reason: string`
- `description?: string`
- `status: number` (`1 = Pending`, `2 = Reviewed`, `3 = Rejected`)
- `statusText: string`
- `resolutionNote?: string`
- `processedBy?: guid`
- `processedByName?: string`
- `processedOn?: datetimeoffset`
- `createdOn: datetimeoffset`

---

## 11. Phu luc loi theo module

### User
- `GetAllActiveUsers`: `401`, `500`

### Profile
- `GetMyProfile`: `401`, `404`, `500`
- `GetByUserId`: `401`, `404`
- `UpdateMyProfile`: `401`, `400`, `404`
- `ChangePassword`: `401`, `400`, `404`

### Post
- `GetFeed`, `GetMyPosts`: `401`
- `GetById`: `401`, `404`
- `Create`: `401`, `400`
- `Update`: `401`, `400`, `403`, `404`
- `Delete`: `401`, `403`, `404`
- `ToggleLike`: `401`, `404`

### Friend
- `SendRequest`: `401`, `400`, `404`
- `AcceptRequest`: `401`, `400`, `404`
- `RejectRequest`: `401`, `404`
- `CancelRequest`: `401`, `404`
- `GetPendingReceivedRequests`, `GetPendingSentRequests`, `GetFriends`: `401`
- `RemoveFriend`: `401`, `400`, `404`
- `Follow`: `401`, `400`, `404`
- `Unfollow`: `401`, `400`, `404`
- `GetFollowers`, `GetFollowing`: `401`
- `GetRelationshipStatus`: `401`, `400`, `404`

### Notification
- `GetMyNotifications`: `401`
- `GetUnreadCount`: `401`
- `MarkAsRead`: `401`, `404`
- `MarkAllAsRead`: `401`

### Report
- `CreatePostReport`: `401`, `400`, `404`
- `GetMyReports`: `401`
- `GetPendingReports`: `401`
- `Process`: `401`, `400`, `404`
