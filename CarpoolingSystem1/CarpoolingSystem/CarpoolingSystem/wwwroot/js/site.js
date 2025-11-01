// Live search on Find page
$(document).on("input", "#SearchFrom, #SearchTo, #SearchDate", function () {
  const q = {
    from: $("#SearchFrom").val(),
    to: $("#SearchTo").val(),
    date: $("#SearchDate").val()
  };
  $.getJSON("/Rides/Find?handler=Search", q, function (rows) {
    const $tbody = $("#results tbody").empty();
    rows.forEach(r => {
      const tr = `
        <tr>
          <td>${r.fromLocation}</td>
          <td>${r.toLocation}</td>
          <td>${r.date}</td>
          <td>${r.time}</td>
          <td>${r.availableSeats}</td>
          <td>
            <form class="d-inline request-form" method="post" action="/Rides/Find?handler=Request">
              <input type="hidden" name="rideId" value="${r.rideId}" />
              <input type="hidden" name="PassengerId" value="${$("#PassengerId").val()}" />
              <button type="submit" class="btn btn-sm btn-primary">Request</button>
            </form>
          </td>
        </tr>`;
      $tbody.append(tr);
    });
  });
});

// Approve/Reject in Mine page
$(document).on("click", ".approve-btn,.reject-btn", function () {
  const id = $(this).data("id");
  const action = $(this).hasClass("approve-btn") ? "Approve" : "Reject";
  $.post(`/Rides/Mine?handler=${action}`, { requestId: id }, function (res) {
    if (res.ok) location.reload();
    else alert(res.message);
  });
});
