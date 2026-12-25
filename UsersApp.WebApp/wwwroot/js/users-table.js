const checkBoxes = Array.from(document.getElementsByClassName("user-checkbox"));
const selectAll = document.getElementById("selectAll");

function updateSelectAllState() {
    let count = checkBoxes.filter(c => c.checked).length;

    if (count == 0) {
        selectAll.checked = false;
        selectAll.indeterminate = false;
    }
    else if (count == checkBoxes.length) {
        selectAll.checked = true;
        selectAll.indeterminate = false;
    }
    else {
        selectAll.checked = true;
        selectAll.indeterminate = true;
    }
}

checkBoxes.forEach(c => {
    c.addEventListener("change", updateSelectAllState)
});

selectAll.addEventListener("change", () => {
    checkBoxes.forEach(c => c.checked = selectAll.checked);
});
