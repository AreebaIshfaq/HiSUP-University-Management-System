function openLogin(role) {
    const modal = document.getElementById("loginModal");
    const loginTitle = document.getElementById("loginTitle");
    const leftTitle = document.getElementById("leftTitle");
    const leftMsg = document.getElementById("leftMsg");
    const loginRole = document.getElementById("loginRole");

    const messages = {
        Student: "Welcome Student! Access attendance, courses, results and transcript records.",
        Faculty: "Welcome Faculty! Manage attendance, courses, marks and academic records.",
        Finance: "Welcome Finance Team! Manage fee payments and financial reports.",
        Admin: "Welcome Admin! Control users, departments and complete portal operations.",
        General: "Welcome to HiSUP! Login to access your university dashboard."
    };

    if (loginTitle) {
        loginTitle.innerText = role + " Login";
    }

    if (leftTitle) {
        leftTitle.innerText = role + " Portal";
    }

    if (leftMsg) {
        leftMsg.innerText = messages[role] || messages.General;
    }

    if (loginRole) {
        loginRole.value = role;
    }

    if (modal) {
        modal.style.display = "flex";
    }
}
function openPortalChooser() {
    const chooser = document.getElementById("portalChooser");

    if (chooser) {
        chooser.style.display = "flex";
    }
}

function closePortalChooser() {
    const chooser = document.getElementById("portalChooser");

    if (chooser) {
        chooser.style.display = "none";
    }
}

function choosePortal(role) {
    closePortalChooser();
    openLogin(role);
}
function closeLogin() {
    const modal = document.getElementById("loginModal");
    if (modal) modal.style.display = "none";
}

window.onclick = function (event) {

    const loginModal = document.getElementById("loginModal");
    const portalChooser = document.getElementById("portalChooser");

    const studentModal = document.getElementById("studentModal");
    const facultyModal = document.getElementById("facultyModal");
    const departmentModal = document.getElementById("departmentModal");
    const programModal = document.getElementById("programModal");
    const courseModal = document.getElementById("courseModal");
    const sectionModal = document.getElementById("sectionModal");
    const enrollmentModal = document.getElementById("enrollmentModal");

    if (loginModal && event.target === loginModal)
        closeLogin();

    if (portalChooser && event.target === portalChooser)
        closePortalChooser();

    if (studentModal && event.target === studentModal)
        closeStudentForm();

    if (facultyModal && event.target === facultyModal)
        closeFacultyForm();

    if (departmentModal && event.target === departmentModal)
        closeDepartmentForm();

    if (programModal && event.target === programModal)
        closeProgramForm();

    if (courseModal && event.target === courseModal)
        closeCourseForm();

    if (sectionModal && event.target === sectionModal)
        closeSectionForm();

    if (enrollmentModal && event.target === enrollmentModal)
        closeEnrollmentForm();
};

function loginUser() {
    const title = document.getElementById("loginTitle")?.innerText || "";

    if (title.includes("Admin")) {
        window.location.href = "/Admin/Dashboard";
    }
    else if (title.includes("Student")) {
        window.location.href = "/Student/Dashboard";
    }
    else if (title.includes("Faculty")) {
        window.location.href = "/Faculty/Dashboard";
    }
    else if (title.includes("Finance")) {
        alert("Finance dashboard abhi create nahi hua.");
    }
    else {
        alert("Please select a portal first.");
    }
}

/* =========================
   STUDENT MANAGEMENT
========================= */

function openStudentForm() {
    const modal = document.getElementById("studentModal");
    if (modal) modal.style.display = "flex";
}

function closeStudentForm() {
    const modal = document.getElementById("studentModal");
    if (modal) modal.style.display = "none";
}

function getSelectedProgramCode() {
    const programSelect = document.getElementById("program");

    if (!programSelect || programSelect.selectedIndex < 0) {
        return "";
    }

    const selectedOption = programSelect.options[programSelect.selectedIndex];

    let programCode =
        selectedOption.getAttribute("data-code") ||
        selectedOption.textContent.split("-")[0].trim();

    programCode = programCode.toUpperCase();

    if (programCode.startsWith("BS")) {
        programCode = programCode.substring(2);
    }

    return programCode;
}

function generateStudentData() {
    const batch = document.getElementById("batch")?.value;
    const rollInput = document.getElementById("rollNo");
    const programCode = getSelectedProgramCode();

    if (programCode && batch && rollInput) {
        const shortYear = batch.slice(2);
        const prefix = `${shortYear}-${programCode}-`;

        if (!rollInput.value || !rollInput.value.startsWith(prefix)) {
            rollInput.value = prefix;
        }

        completeRollNo();
    }
}

function completeRollNo() {
    const batch = document.getElementById("batch")?.value;
    const rollInput = document.getElementById("rollNo");
    const emailInput = document.getElementById("email");
    const programCode = getSelectedProgramCode();

    if (!rollInput || !emailInput) return;

    if (!programCode || !batch) {
        emailInput.value = "";
        return;
    }

    const prefix = `${batch.slice(2)}-${programCode}-`;

    if (!rollInput.value.startsWith(prefix)) {
        rollInput.value = prefix;
    }

    let digits = rollInput.value.replace(prefix, "").replace(/\D/g, "");

    rollInput.value = prefix + digits;

    if (digits.length > 0) {
        emailInput.value = `${rollInput.value.toLowerCase()}@student.hitecuni.edu.pk`;
    }
    else {
        emailInput.value = "";
    }
}

function generatePassword() {
    const random = Math.floor(1000 + Math.random() * 9000);
    const passwordBox = document.getElementById("password");

    if (passwordBox) {
        passwordBox.value = "Stu@" + random;
    }
}

/* =========================
   FACULTY MANAGEMENT
========================= */

function openFacultyForm() {
    const modal = document.getElementById("facultyModal");
    if (modal) modal.style.display = "flex";
}

function closeFacultyForm() {
    const modal = document.getElementById("facultyModal");
    if (modal) modal.style.display = "none";
}

function generateFacultyCode() {
    const codeInput = document.getElementById("facultyCode");

    if (codeInput && codeInput.value.trim() === "") {
        codeInput.value = "FAC-";
    }

    generateFacultyEmail();
}

function generateFacultyEmail() {
    const code = document.getElementById("facultyCode")?.value || "";
    const emailInput = document.getElementById("facultyEmail");

    if (!emailInput) return;

    if (code.length > 4) {
        emailInput.value = code.toLowerCase() + "@faculty.hitecuni.edu.pk";
    }
    else {
        emailInput.value = "";
    }
}

function generateFacultyPassword() {
    const random = Math.floor(1000 + Math.random() * 9000);
    const pass = document.getElementById("facultyPassword");

    if (pass) {
        pass.value = "Fac@" + random;
    }
}

/* =========================
   DEPARTMENT MANAGEMENT
========================= */

function openDepartmentForm() {
    const modal = document.getElementById("departmentModal");
    if (modal) modal.style.display = "flex";
}

function closeDepartmentForm() {
    const modal = document.getElementById("departmentModal");
    if (modal) modal.style.display = "none";
}

/* =========================
   PROGRAM MANAGEMENT
========================= */

function openProgramForm() {
    const modal = document.getElementById("programModal");
    if (modal) modal.style.display = "flex";
}

function closeProgramForm() {
    const modal = document.getElementById("programModal");
    if (modal) modal.style.display = "none";
}
function openCourseForm() {
    const modal = document.getElementById("courseModal");
    if (modal) modal.style.display = "flex";
}

function closeCourseForm() {
    const modal = document.getElementById("courseModal");
    if (modal) modal.style.display = "none";
}
function openSectionForm() {
    const modal = document.getElementById("sectionModal");
    if (modal) modal.style.display = "flex";
}

function closeSectionForm() {
    const modal = document.getElementById("sectionModal");
    if (modal) modal.style.display = "none";
}
function openEnrollmentForm() {
    const modal = document.getElementById("enrollmentModal");
    if (modal) modal.style.display = "flex";
}

function closeEnrollmentForm() {
    const modal = document.getElementById("enrollmentModal");
    if (modal) modal.style.display = "none";
}