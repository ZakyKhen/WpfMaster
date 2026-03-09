# פרומפט: קישור תלמיד למורה (שיוך לכיתה)

## מטרה
הוסף אפשרות לאדמין לשייך תלמידים לכיתות בטופס הוספה/עריכת משתמש. הקשר: תלמיד → כיתה → מורה (המורה משויך לכיתה).

## דרישות

### Backend
- [ ] `AdminController.AddUser` — תמיכה ב-`classId` בבקשה (AdminAddUserRequest)
- [ ] `AdminController.UpdateUser` — כבר תומך ב-classId, לוודא שעובד
- [ ] `AdminUserDto` — הוסף `ClassId` ו-`ClassName` (או ClassCode) לתצוגה
- [ ] `AdminController.GetUsers` — החזר ClassId לכל משתמש

### Frontend
- [ ] `AdminUserDto` (Models) — הוסף `ClassId`, `ClassName`/`ClassCode`
- [ ] `AdminUsersViewModel` — רשימת כיתות (`Classes`), `FormClassId`, טעינה מ-`GetAdminClassesAsync`
- [ ] `AdminUsersView.xaml` — ComboBox "כיתה" (רק כשהתפקיד = User), קישור ל-`FormClassId`
- [ ] `ApiService.AddUserAsync` — הוסף פרמטר `classId`
- [ ] `ApiService.UpdateUserAsync` — כבר תומך ב-classId

### לוגיקה
- שדה "כיתה" יוצג רק כאשר `FormRole == "User"` (תלמיד)
- רשימת הכיתות מגיעה מ-`GetAdminClassesAsync` (admin/classes)
- בעת שמירה: אם תלמיד — שלח `classId` ל-API

## קבצים רלוונטיים
- `SRC/Backend/Controllers/AdminController.cs`
- `SRC/Frontend/WpfMaster.App/ViewModels/Admin/AdminUsersViewModel.cs`
- `SRC/Frontend/WpfMaster.App/Views/Admin/AdminUsersView.xaml`
- `SRC/Frontend/WpfMaster.App/Services/ApiService.cs`
- `SRC/Frontend/WpfMaster.App/Models/AdminUserDto.cs`

## הערות
- כיתות נוצרות via seed (לוח בקרה → יצירת כיתות)
- מורה משויך לכיתה ב-`classes.teacher_id`
- תלמיד משויך לכיתה ב-`users.class_id`
