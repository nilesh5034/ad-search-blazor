// jQuery AJAX Search Script

// Ad Search
$('#adSearchBtn').click(function() {
    searchAds();
});

$('#adSearchInput').keypress(function(e) {
    if (e.which == 13) {
        searchAds();
        return false;
    }
});

function searchAds() {
    const searchTerm = $('#adSearchInput').val().trim();
    
    if (!searchTerm) {
        $('#adSearchResults').html('<div class="alert alert-warning">Please enter a search term</div>');
        return;
    }

    $('#adSearchLoading').removeClass('d-none');
    $('#adSearchResults').html('');

    $.ajax({
        url: '/Home/SearchAdsAjax',
        type: 'GET',
        data: { searchTerm: searchTerm },
        success: function(response) {
            $('#adSearchLoading').addClass('d-none');
            displayAdResults(response);
        },
        error: function() {
            $('#adSearchLoading').addClass('d-none');
            $('#adSearchResults').html('<div class="alert alert-danger">Error occurred while searching</div>');
        }
    });
}

function displayAdResults(response) {
    let html = '';

    if (response.count > 0) {
        html += '<div class="alert alert-info">Found <strong>' + response.count + '</strong> ad(s) matching "' + response.searchTerm + '"</div>';
        html += '<div class="row">';

        response.data.forEach(function(ad) {
            const createdDate = new Date(ad.createdDate).toLocaleDateString('en-US', { 
                year: 'numeric', 
                month: 'short', 
                day: 'numeric' 
            });

            html += `
                <div class="col-md-6 mb-4">
                    <div class="card h-100 shadow-sm ad-card">
                        <div class="card-body">
                            <h5 class="card-title">${ad.title}</h5>
                            <p class="card-text text-muted">${ad.description}</p>
                            <div class="d-flex justify-content-between align-items-center mb-3">
                                <span class="badge bg-secondary">${ad.category}</span>
                                <span class="h5 mb-0 text-success">$${parseFloat(ad.price).toFixed(2)}</span>
                            </div>
                            <small class="text-muted d-block mb-3">Posted: ${createdDate}</small>
                        </div>
                        <div class="card-footer bg-white">
                            <button class="btn btn-sm btn-info w-100" onclick="viewUserDetails(${ad.userId})">View Seller</button>
                        </div>
                    </div>
                </div>
            `;
        });

        html += '</div>';
    } else {
        html = '<div class="alert alert-warning"><h5>No ads found</h5><p>Try searching with different keywords.</p></div>';
    }

    $('#adSearchResults').html(html);
}

// View User Details in Modal
function viewUserDetails(userId) {
    const modal = new bootstrap.Modal(document.getElementById('userDetailsModal'));
    
    $.ajax({
        url: '/Home/GetUserDetailsAjax',
        type: 'GET',
        data: { id: userId },
        success: function(response) {
            if (response.success) {
                displayUserDetailsModal(response.data);
                modal.show();
            }
        },
        error: function() {
            $('#userDetailsContent').html('<div class="alert alert-danger">Error loading seller details</div>');
        }
    });
}

function displayUserDetailsModal(data) {
    const user = data.user;
    const ads = data.ads;
    const createdDate = new Date(user.createdDate).toLocaleDateString('en-US', { 
        year: 'numeric', 
        month: 'short', 
        day: 'numeric' 
    });
    const statusBadge = user.isActive ? '<span class="badge bg-success">Active</span>' : '<span class="badge bg-secondary">Inactive</span>';

    let html = `
        <div class="row mb-3">
            <div class="col-md-8">
                <h5>${user.fullName}</h5>
                <p class="text-muted">@${user.username}</p>
            </div>
            <div class="col-md-4 text-end">
                ${statusBadge}
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
                <label class="form-label"><strong>Email:</strong></label>
                <p><a href="mailto:${user.email}">${user.email}</a></p>
            </div>
            <div class="col-md-6">
                <label class="form-label"><strong>City:</strong></label>
                <p>${user.city}</p>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
                <label class="form-label"><strong>Member Since:</strong></label>
                <p>${createdDate}</p>
            </div>
            <div class="col-md-6">
                <label class="form-label"><strong>User ID:</strong></label>
                <p>${user.id}</p>
            </div>
        </div>

        <hr>
        <h6>Posted Ads</h6>
    `;

    if (ads.length > 0) {
        html += '<div class="row">';
        ads.forEach(function(ad) {
            const adDate = new Date(ad.createdDate).toLocaleDateString('en-US', { 
                year: 'numeric', 
                month: 'short', 
                day: 'numeric' 
            });
            html += `
                <div class="col-md-6 mb-2">
                    <div class="card">
                        <div class="card-body p-2">
                            <h6 class="card-title">${ad.title}</h6>
                            <p class="card-text text-muted small">${ad.description}</p>
                            <div class="d-flex justify-content-between">
                                <span class="badge bg-secondary">${ad.category}</span>
                                <span class="text-success fw-bold">$${parseFloat(ad.price).toFixed(2)}</span>
                            </div>
                        </div>
                    </div>
                </div>
            `;
        });
        html += '</div>';
    } else {
        html += '<div class="alert alert-info mb-0">This seller has not posted any ads yet.</div>';
    }

    $('#userDetailsContent').html(html);
}
